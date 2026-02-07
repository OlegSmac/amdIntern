# ---------- BUILD ----------
FROM node:20-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .
RUN npm run build

# ---------- RUN ----------
FROM nginx:alpine

COPY --from=build /app/dist /usr/share/nginx/html
# SPA fallback: serve index.html for client routes so refresh (F5) doesn't 404
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80

