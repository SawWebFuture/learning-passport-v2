#!/bin/bash
# Development Environment Setup Script for Learning Passport
# This script helps set up the development environment on macOS

set -e

echo "🚀 Learning Passport Development Environment Setup"
echo "=================================================="
echo ""

# Colors for output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

# Check prerequisites
echo "📋 Checking prerequisites..."

# Check Docker
if ! command -v docker &> /dev/null; then
    echo -e "${RED}❌ Docker is not installed. Please install Docker Desktop.${NC}"
    exit 1
else
    echo -e "${GREEN}✅ Docker found: $(docker --version)${NC}"
fi

# Check .NET SDK
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}❌ .NET SDK is not installed. Please install .NET 8.0 SDK.${NC}"
    exit 1
else
    echo -e "${GREEN}✅ .NET SDK found: $(dotnet --version)${NC}"
fi

# Check Node.js
if ! command -v node &> /dev/null; then
    echo -e "${RED}❌ Node.js is not installed. Please install Node.js.${NC}"
    exit 1
else
    echo -e "${GREEN}✅ Node.js found: $(node --version)${NC}"
    echo -e "${YELLOW}⚠️  Note: README suggests Node v16.19.1, but v24 should work${NC}"
fi

echo ""
echo "📦 Step 1: Building React Frontend Applications"
echo "-----------------------------------------------"

# Build Admin React App
echo "Building Admin React App..."
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Scripts/react

if [ ! -d "node_modules" ]; then
    echo "Installing dependencies for admin app..."
    npm install
fi

if [ ! -d "dist" ]; then
    echo "Building admin app (skipping generate-loc for macOS)..."
    npm run clean
    npm run build-app || echo -e "${YELLOW}⚠️  Build may have warnings, continuing...${NC}"
else
    echo -e "${GREEN}✅ Admin app already built${NC}"
fi

# Build Learner React App
echo ""
echo "Building Learner React App..."
cd ../reactLearner

if [ ! -d "node_modules" ]; then
    echo "Installing dependencies for learner app..."
    npm install
fi

if [ ! -d "dist" ]; then
    echo "Building learner app (skipping generate-loc for macOS)..."
    npm run clean
    npm run build-app || echo -e "${YELLOW}⚠️  Build may have warnings, continuing...${NC}"
else
    echo -e "${GREEN}✅ Learner app already built${NC}"
fi

cd ../../../../../../..

echo ""
echo "🐳 Step 2: Starting Docker Services"
echo "------------------------------------"

# Check if Docker is running
if ! docker info &> /dev/null; then
    echo -e "${RED}❌ Docker is not running. Please start Docker Desktop.${NC}"
    exit 1
fi

# Start SQL Server and Azurite
echo "Starting SQL Server and Azurite..."
docker-compose up -d sqlserver azurite

echo "Waiting for SQL Server to be ready..."
sleep 10

# Check SQL Server logs
echo "Checking SQL Server status..."
docker logs mlx-sqlserver --tail 20

echo ""
echo "🗄️  Step 3: Initializing Database"
echo "---------------------------------"

echo "Running database initialization..."
docker-compose up init-db

echo ""
echo "✅ Setup Complete!"
echo "=================="
echo ""
echo "Next steps:"
echo "1. To run the application with Docker:"
echo "   docker-compose up --build mlxweb"
echo ""
echo "2. To run the application locally:"
echo "   cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite"
echo "   dotnet restore"
echo "   dotnet run"
echo ""
echo "3. Access the application at:"
echo "   - Docker: http://localhost:8080"
echo "   - Local:  http://localhost:5000"
echo ""
echo "For more details, see DEVELOPMENT_SETUP.md"
