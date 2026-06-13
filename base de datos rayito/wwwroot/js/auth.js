window.rayitoAuth = {
    clearClientSession: () => {
        try {
            window.localStorage.clear();
        } catch {
        }

        try {
            window.sessionStorage.clear();
        } catch {
        }

        try {
            const cookies = document.cookie ? document.cookie.split(";") : [];

            for (const cookie of cookies) {
                const separator = cookie.indexOf("=");
                const name = separator >= 0 ? cookie.substring(0, separator).trim() : cookie.trim();

                if (!name) {
                    continue;
                }

                document.cookie = `${name}=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/`;
                document.cookie = `${name}=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; SameSite=Lax`;
            }
        } catch {
        }
    }
};
