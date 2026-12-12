// API Base URL - 👇 APNA PORT YAHAN LIKHO 👇
const API_BASE_URL = `${window.location.origin}/api`;

const api = {
    getToken: function () {
        return localStorage.getItem('token');
    },

    setToken: function (token) {
        localStorage.setItem('token', token);
    },

    removeToken: function () {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
    },

    getUser: function () {
        const user = localStorage.getItem('user');
        return user ? JSON.parse(user) : null;
    },

    setUser: function (user) {
        localStorage.setItem('user', JSON.stringify(user));
    },

    fetch: async function (endpoint, options = {}) {
        const token = this.getToken();

        const defaultHeaders = {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        };

        if (token) {
            defaultHeaders['Authorization'] = `Bearer ${token}`;
        }

        const config = {
            ...options,
            headers: {
                ...defaultHeaders,
                ...options.headers
            }
        };

        const fullUrl = `${API_BASE_URL}${endpoint}`;
        console.log('🌐 API Request:', config.method, fullUrl);

        try {
            const response = await fetch(fullUrl, config);
            console.log('📥 API Response Status:', response.status);

            // Response ka text pehle nikalo (taake error case mein bhi dikhe)
            const responseText = await response.text();
            console.log('📄 API Response Body:', responseText);

            if (response.status === 401) {
                this.removeToken();
                window.location.href = '/Account/Login';
                throw new Error('Session expired. Please login again.');
            }

            // Agar response khaali hai toh error throw karo
            if (!responseText || responseText.trim() === '') {
                throw new Error(`Server returned empty response (Status: ${response.status})`);
            }

            // JSON parse karne ki koshish karo
            let data;
            try {
                data = JSON.parse(responseText);
            } catch (parseError) {
                console.error('❌ JSON Parse Error:', parseError);
                console.error('❌ Raw Response:', responseText);
                throw new Error(`Server returned invalid JSON. Check console for details. Status: ${response.status}`);
            }

            if (!response.ok) {
                throw new Error(data.message || `API Error (Status: ${response.status})`);
            }
                
            return data;
        } catch (error) {
            console.error('❌ API Error:', error);
            throw error;
        }
    },

    get: function (endpoint) {
        return this.fetch(endpoint, { method: 'GET' });
    },

    post: function (endpoint, body) {
        return this.fetch(endpoint, {
            method: 'POST',
            body: JSON.stringify(body)
        });
    },

    put: function (endpoint, body) {
        return this.fetch(endpoint, {
            method: 'PUT',
            body: JSON.stringify(body)
        });
    }
};