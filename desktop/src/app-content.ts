import { readFile } from 'node:fs/promises';
import { extname, resolve, sep } from 'node:path';

const MIME_TYPES: Readonly<Record<string, string>> = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'text/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.json': 'application/json; charset=utf-8',
  '.ico': 'image/x-icon',
  '.png': 'image/png',
  '.svg': 'image/svg+xml',
  '.woff2': 'font/woff2',
};

/** En-têtes utiles à l'API ; les autres décrivent la fenêtre et ne la regardent pas. */
const FORWARDED_HEADERS = ['accept', 'content-type', 'x-player-riot-id', 'x-player-region'];

export interface AppContentOptions {
  /** Dossier du front compilé, livré avec l'application. */
  frontDirectory: string;
  /** Adresse du serveur de RecallStats. */
  serverUrl: string;
  /** Envoi d'une requête au serveur. */
  send: (url: string, init: RequestInit) => Promise<Response>;
}

/**
 * Répond aux demandes de la fenêtre dans l'application installée : les écrans viennent du disque,
 * les données du serveur. Pour la page, tout vient de la même adresse : aucun CORS à ouvrir sur l'API.
 */
export function createAppContent({ frontDirectory, serverUrl, send }: AppContentOptions): (request: Request) => Promise<Response> {
  const root = resolve(frontDirectory);

  async function forward(request: Request, path: string): Promise<Response> {
    const headers = new Headers();
    for (const name of FORWARDED_HEADERS) {
      const value = request.headers.get(name);
      if (value !== null) {
        headers.set(name, value);
      }
    }

    const hasBody = request.method !== 'GET' && request.method !== 'HEAD';
    const body = hasBody ? await request.arrayBuffer() : undefined;
    try {
      return await send(new URL(path, serverUrl).href, { method: request.method, headers, body: body?.byteLength ? body : undefined });
    } catch {
      return Response.json(
        { title: 'Server.Unreachable', status: 503, detail: 'Le serveur de RecallStats est injoignable', code: 'Server.Unreachable' },
        { status: 503, headers: { 'content-type': 'application/problem+json' } },
      );
    }
  }

  async function readFront(pathname: string): Promise<Response> {
    let path: string;
    try {
      path = resolve(root, `.${decodeURIComponent(pathname)}`);
    } catch {
      return new Response(null, { status: 400 });
    }

    if (path !== root && !path.startsWith(root + sep)) {
      return new Response(null, { status: 404 });
    }

    // Une adresse sans extension est un écran : c'est le front qui choisit lequel afficher.
    const file = extname(path) === '' ? resolve(root, 'index.html') : path;
    try {
      return new Response(new Uint8Array(await readFile(file)), { headers: { 'content-type': MIME_TYPES[extname(file)] ?? 'application/octet-stream' } });
    } catch {
      return new Response(null, { status: 404 });
    }
  }

  return (request) => {
    const url = new URL(request.url);
    return url.pathname.startsWith('/api/') ? forward(request, url.pathname + url.search) : readFront(url.pathname);
  };
}
