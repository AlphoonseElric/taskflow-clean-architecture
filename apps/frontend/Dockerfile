# ─────────────────────────────────────────────────────────────────────────────
# TaskFlow Frontend — Multi-stage Dockerfile
#
# Build args (set in docker-compose or --build-arg):
#   VITE_API_TASKS_URL      URL for the Tasks API (baked into the JS bundle)
#   VITE_API_IDENTITY_URL   URL for the Identity API (baked into the JS bundle)
#
# NOTE: Vite bakes env vars at build time. Pass them as build args, not runtime env.
# ─────────────────────────────────────────────────────────────────────────────

# ── Stage 1: Build ────────────────────────────────────────────────────────────
FROM node:20-alpine AS build
WORKDIR /app

# Copy dependency manifests first (cache layer)
COPY package.json package-lock.json ./
RUN npm ci --frozen-lockfile

# Build args → Vite env vars
ARG VITE_API_TASKS_URL=http://localhost:8080
ARG VITE_API_IDENTITY_URL=http://localhost:8081
ENV VITE_API_TASKS_URL=$VITE_API_TASKS_URL
ENV VITE_API_IDENTITY_URL=$VITE_API_IDENTITY_URL

COPY . .
RUN npm run build

# ── Stage 2: Serve ────────────────────────────────────────────────────────────
FROM nginx:1.27-alpine AS runtime

# Remove default nginx config
RUN rm /etc/nginx/conf.d/default.conf

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
