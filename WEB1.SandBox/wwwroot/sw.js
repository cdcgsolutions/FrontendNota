self.addEventListener("install", () => {
    self.skipWaiting();
});

self.addEventListener("activate", (event) => {
    event.waitUntil(self.clients.claim());
});

self.addEventListener("fetch", (event) => {
    if (event.request.method !== "GET") return;

    const url = new URL(event.request.url);
    if (url.origin !== self.location.origin) return;
    if (url.pathname.startsWith("/_blazor") || url.pathname.startsWith("/_framework")) return;

    event.respondWith(
        fetch(event.request).catch(() => {
            if (event.request.mode === "navigate") {
                return new Response(
                    "<!DOCTYPE html><html lang='es'><body style='font-family:sans-serif;background:#182328;color:#EDF3F5;display:flex;align-items:center;justify-content:center;height:100vh;margin:0;text-align:center;padding:24px;'><div><h2>Sin conexión</h2><p>Conéctate a internet para sincronizar tus notas.</p></div></body></html>",
                    { headers: { "Content-Type": "text/html; charset=utf-8" } }
                );
            }
            return Response.error();
        })
    );
});

self.addEventListener("push", (event) => {
    let data = {
        title: "Mis Notas",
        body: "Tienes una actualización en tus notas compartidas.",
        url: "/"
    };

    if (event.data) {
        try {
            const parsed = event.data.json();
            data.title = parsed.title || data.title;
            data.body = parsed.body || data.body;
            data.url = parsed.url || "/";
        } catch {
            data.body = event.data.text() || data.body;
        }
    }

    const options = {
        body: data.body,
        icon: "/icons/icon-192.png",
        badge: "/icons/icon-192.png",
        tag: "mis-notas-push",
        renotify: true,
        data: { url: data.url }
    };

    event.waitUntil(self.registration.showNotification(data.title, options));
});

self.addEventListener("notificationclick", (event) => {
    event.notification.close();
    const targetUrl = (event.notification.data && event.notification.data.url) || "/";

    event.waitUntil(
        self.clients.matchAll({ type: "window", includeUncontrolled: true }).then((clientList) => {
            for (const client of clientList) {
                if ("focus" in client) {
                    return client.focus();
                }
            }
            if (self.clients.openWindow) {
                return self.clients.openWindow(targetUrl);
            }
        })
    );
});
