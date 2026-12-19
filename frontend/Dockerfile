# Multi-stage build, like the API's Dockerfile:
#   stage 1 (node)  builds the React app into plain HTML/CSS/JS files
#   stage 2 (nginx) serves those files; Node.js is not in the final image

# ---------- Stage 1: build ----------
FROM node:24-alpine AS build
WORKDIR /app

# Dependencies first: this layer stays cached until package*.json change.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npm run build

# ---------- Stage 2: serve ----------
FROM nginx:alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
