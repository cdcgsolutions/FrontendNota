window.notificacionesHelper = {
    isSupported: function () {
        return typeof window !== "undefined"
            && "serviceWorker" in navigator
            && "PushManager" in window
            && "Notification" in window;
    },

    getPermission: function () {
        if (typeof Notification === "undefined") return "unsupported";
        return Notification.permission || "default";
    },

    getNombreSugerido: function () {
        const ua = navigator.userAgent || "";
        if (/Android/i.test(ua)) return "Celular Android";
        if (/iPhone|iPad|iPod/i.test(ua)) return "iPhone / iPad";
        if (/Windows/i.test(ua)) return "PC Windows";
        if (/Mac/i.test(ua)) return "Mac";
        return "Navegador";
    },

    urlBase64ToUint8Array: function (base64String) {
        const padding = "=".repeat((4 - (base64String.length % 4)) % 4);
        const base64 = (base64String + padding).replace(/-/g, "+").replace(/_/g, "/");
        const rawData = window.atob(base64);
        const outputArray = new Uint8Array(rawData.length);
        for (let i = 0; i < rawData.length; ++i) {
            outputArray[i] = rawData.charCodeAt(i);
        }
        return outputArray;
    },

    arrayBufferToBase64Url: function (buffer) {
        const bytes = new Uint8Array(buffer);
        let binary = "";
        for (let i = 0; i < bytes.byteLength; i++) {
            binary += String.fromCharCode(bytes[i]);
        }
        return btoa(binary).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/, "");
    },

    suscribir: async function (vapidPublicKey) {
        if (!this.isSupported()) {
            throw new Error("Este navegador no soporta notificaciones Web Push.");
        }

        const permission = await Notification.requestPermission();
        if (permission !== "granted") {
            throw new Error("Permiso de notificaciones denegado por el navegador.");
        }

        const registration = await navigator.serviceWorker.register("/sw.js");
        await navigator.serviceWorker.ready;

        let subscription = await registration.pushManager.getSubscription();
        if (!subscription) {
            subscription = await registration.pushManager.subscribe({
                userVisibleOnly: true,
                applicationServerKey: this.urlBase64ToUint8Array(vapidPublicKey)
            });
        }

        const rawKey = subscription.getKey("p256dh");
        const rawAuth = subscription.getKey("auth");
        if (!rawKey || !rawAuth) {
            throw new Error("No se pudieron obtener las claves de cifrado de la suscripción.");
        }

        return {
            endpoint: subscription.endpoint,
            p256dh: this.arrayBufferToBase64Url(rawKey),
            auth: this.arrayBufferToBase64Url(rawAuth)
        };
    }
};

if (typeof window !== "undefined" && "serviceWorker" in navigator) {
    window.addEventListener("load", () => {
        navigator.serviceWorker.register("/sw.js").catch(() => { });
    });
}
