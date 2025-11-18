FROM mcr.microsoft.com/dotnet/sdk:6.0

WORKDIR /src

# Copy project files and dependencies
COPY *.csproj ./
COPY *.cs ./
COPY Patches/ ./Patches/
COPY LangFiles/ ./LangFiles/
COPY lib/ ./lib/
COPY Assets/ ./Assets/

# Build will happen when container runs
CMD ["dotnet", "build", "-c", "Release", "-o", "/output"]
