variable "IMAGE_TAG" {
    default = "ghcr.io/mohammad-hosein-shahpouri/packman-server"
    description = "Base image tag for the application"
}

variable "VERSION" {
    default = "latest"
    description = "Version tag for the application"
}


group "default" {
    targets = ["packman-server"]
}

target "base" {
    context    = "."
    platforms  = ["linux/amd64"]
}

target "packman-server" {
    inherits   = ["base"]
    dockerfile = "src/PackManServer/Dockerfile"
    tags       = [
      "${IMAGE_TAG}:${VERSION}"
    ]
}