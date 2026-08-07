import axios, { type AxiosInstance } from "axios";

const AUTH_BASE_URL = import.meta.env.VITE_AUTH_API_BASE_URL ?? "http://localhost:5001/api";

let isRefreshing = false;
let pendingRequests: Array<() => void> = [];

const PUBLIC_AUTH_PATHS = ["/auth/login", "/auth/register", "/auth/forgot-password", "/auth/reset-password", "/auth/refresh"];

function isPublicAuthRequest(url?: string): boolean {
  if (!url) return false;
  return PUBLIC_AUTH_PATHS.some((path) => url.includes(path));
}

function createApiClient(baseURL: string): AxiosInstance {
  const client = axios.create({ baseURL });

  client.interceptors.request.use((config) => {
    const token = localStorage.getItem("accessToken");
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  });

  client.interceptors.response.use(
    (response) => response,
    async (error) => {
      const originalRequest = error.config;

      if (
        error.response?.status !== 401 ||
        originalRequest._retry ||
        isPublicAuthRequest(originalRequest.url)
      ) {
        return Promise.reject(error);
      }

      if (isRefreshing) {
        return new Promise((resolve) => {
          pendingRequests.push(() => resolve(client(originalRequest)));
        });
      }

      originalRequest._retry = true;
      isRefreshing = true;

      try {
        const refreshToken = localStorage.getItem("refreshToken");
        const { data } = await axios.post(`${AUTH_BASE_URL}/auth/refresh`, { refreshToken });
        localStorage.setItem("accessToken", data.accessToken);
        localStorage.setItem("refreshToken", data.refreshToken);
        pendingRequests.forEach((cb) => cb());
        pendingRequests = [];
        return client(originalRequest);
      } catch (refreshError) {
        localStorage.removeItem("accessToken");
        localStorage.removeItem("refreshToken");
        window.location.href = "/login";
        return Promise.reject(refreshError);
      } finally {
        isRefreshing = false;
      }
    },
  );

  return client;
}

export const authApiClient = createApiClient(AUTH_BASE_URL);

export const tripApiClient = createApiClient(
  import.meta.env.VITE_TRIP_API_BASE_URL ?? "http://localhost:5003/api",
);

export const userApiClient = createApiClient(
  import.meta.env.VITE_USER_API_BASE_URL ?? "http://localhost:5002/api",
);

export const expenseApiClient = createApiClient(
  import.meta.env.VITE_EXPENSE_API_BASE_URL ?? "http://localhost:5004/api",
);
