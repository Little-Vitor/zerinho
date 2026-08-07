# Build de contexto: pasta frontend/
# docker build -f frontend/Dockerfile frontend/

FROM node:20-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
# As variáveis VITE_* precisam existir em build-time (ficam embutidas no bundle)
ARG VITE_AUTH_API_BASE_URL
ARG VITE_TRIP_API_BASE_URL
ARG VITE_USER_API_BASE_URL
ARG VITE_EXPENSE_API_BASE_URL
RUN npm run build

FROM nginx:1.27-alpine AS runtime
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
