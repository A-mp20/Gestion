FROM node:22-alpine AS build
WORKDIR /app

COPY frontend/project-hub-web/package.json frontend/project-hub-web/package-lock.json ./
RUN npm ci

COPY frontend/project-hub-web/ ./
ARG VITE_API_URL=http://localhost:5164
ENV VITE_API_URL=${VITE_API_URL}
RUN npm run build

FROM nginx:alpine AS runtime
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
