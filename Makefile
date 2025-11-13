# Makefile for the GatewaySolution IoT Edge Modules
#
# This Makefile helps automate the process of building and pushing
# Docker images for different architectures.

# --- Variables ---
# Use ?= to allow overriding from the command line.
# Example: make build-all TAG=0.2.0 REGISTRY=myotherregistry.azurecr.io

# Your container registry (e.g., Azure Container Registry)
REGISTRY ?= edgegatewaymodules.azurecr.io

# The name of your module's image
IMAGE_NAME ?= iothubmodule

# The version tag for the images
TAG ?= 0.1.0

# --- Derived Variables (do not change) ---
MODULE_DIR = modules/IoTHubModule
IMAGE_BASE = $(REGISTRY)/$(IMAGE_NAME)
IMAGE_AMD64 = $(IMAGE_BASE):$(TAG)-amd64
IMAGE_ARM64 = $(IMAGE_BASE):$(TAG)-arm64

# --- Targets ---

# The .PHONY declaration tells 'make' that these are command targets,
# not files to be created.
.PHONY: all build-amd64 build-arm64 build-all push-amd64 push-arm64 push-all deploy-all help

# The default target that runs when you just type 'make'
default: help

# Build the amd64 image for Intel/AMD-based devices
build-amd64:
	@echo "Building AMD64 image: $(IMAGE_AMD64)"
	docker buildx build \
		--platform linux/amd64 \
		-f $(MODULE_DIR)/Dockerfile.amd64 \
		-t $(IMAGE_AMD64) \
		--load \
		.

# Build the arm64 image for ARM-based devices (e.g., Raspberry Pi)
build-arm64:
	@echo "Building ARM64 image: $(IMAGE_ARM64)"
	docker buildx build \
		--platform linux/arm64 \
		-f $(MODULE_DIR)/Dockerfile.arm64 \
		-t $(IMAGE_ARM64) \
		--load \
		.

# Build images for all supported architectures
build-all: build-amd64 build-arm64

# Push the amd64 image to the container registry
push-amd64:
	@echo "Pushing AMD64 image: $(IMAGE_AMD64)"
	docker push $(IMAGE_AMD64)

# Push the arm64 image to the container registry
push-arm64:
	@echo "Pushing ARM64 image: $(IMAGE_ARM64)"
	docker push $(IMAGE_ARM64)

# Push all previously built images
push-all: push-amd64 push-arm64

# BEST PRACTICE: Build and push a multi-platform manifest list
# This creates a single image tag that works for both architectures.
# Your IoT Edge deployment manifest only needs to reference this one tag.
deploy-all:
	@echo "Building and pushing multi-arch manifest for $(IMAGE_BASE):$(TAG)"
	docker buildx build \
		--platform linux/amd64,linux/arm64 \
		-f $(MODULE_DIR)/Dockerfile.amd64 \
		-t $(IMAGE_BASE):$(TAG) \
		--push \
		.

# Display help information
help:
	@echo ""
	@echo "Usage: make [target]"
	@echo ""
	@echo "------------------------------------------------------------------"
	@echo "Targets:"
	@echo "  build-amd64       Build the Docker image for linux/amd64."
	@echo "  build-arm64       Build the Docker image for linux/arm64."
	@echo "  build-all         Build Docker images for all architectures."
	@echo ""
	@echo "  push-amd64        Push the amd64 image to the registry."
	@echo "  push-arm64        Push the arm64 image to the registry."
	@echo "  push-all          Push all locally built architecture images."
	@echo ""
	@echo "  deploy-all        Build and push a multi-arch manifest. (RECOMMENDED)"
	@echo "------------------------------------------------------------------"
	@echo ""
	@echo "You can override variables on the command line:"
	@echo "  make deploy-all TAG=1.0.0 REGISTRY=myacr.azurecr.io"
	@echo ""