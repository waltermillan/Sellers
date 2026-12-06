# Build stage
FROM node:22-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npx ng build \
 && cd dist/to-do-list/browser \
 && (test -f index.csr.html || cp index.html index.csr.html)

# Runtime stage: nginx serves the static files
FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/to-do-list/browser /usr/share/nginx/html
EXPOSE 80
