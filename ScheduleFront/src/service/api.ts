import axios from 'axios';

const api = axios.create({
  baseURL: 'https://localhost:7173/',
  headers: {
    // 'Content-Type': 'application/json',
    'accept': 'text/plain',
  },
});

api.interceptors.request.use((config) => {
  return config;
});

export default api;