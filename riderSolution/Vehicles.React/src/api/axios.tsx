import axios from 'axios';

export const BASE_URL = import.meta.env.VITE_API_BASE_URL;
export const MINIO_URL = import.meta.env.VITE_MINIO_URL;

const axiosInstance = axios.create({
    baseURL: BASE_URL
});

export const axiosPrivate = axios.create({
    baseURL: BASE_URL,
    headers: { 'Content-Type': 'application/json' }
})

axiosPrivate.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem('authToken');
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    }, 
    (error) => Promise.reject(error)
);

export default axiosInstance;