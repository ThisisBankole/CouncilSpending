
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG CACHEBUST=1 
WORKDIR /src


COPY ["src/CouncilSpending.Api/CouncilSpending.Api.csproj", "src/CouncilSpending.Api/"]
COPY ["src/CouncilSpending.Application/CouncilSpending.Application.csproj", "src/CouncilSpending.Application/"]
COPY ["src/CouncilSpending.Domain/CouncilSpending.Domain.csproj", "src/CouncilSpending.Domain/"]
COPY ["src/CouncilSpending.Infrastructure/CouncilSpending.Infrastructure.csproj", "src/CouncilSpending.Infrastructure/"]
RUN dotnet restore "src/CouncilSpending.Api/CouncilSpending.Api.csproj"
RUN echo "Cache bust: $CACHEBUST" 


COPY . .
WORKDIR "/src/src/CouncilSpending.Api"
RUN dotnet build "CouncilSpending.Api.csproj" -c Release -o /app/build
RUN dotnet publish "CouncilSpending.Api.csproj" -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# cloudflared sidecar: tunnels 127.0.0.1:5432 to the homelab Postgres when
# PG_TUNNEL_HOSTNAME is set (Cloudflare Containers deployment)
ADD https://github.com/cloudflare/cloudflared/releases/latest/download/cloudflared-linux-amd64 /usr/local/bin/cloudflared
COPY entrypoint.sh /app/entrypoint.sh
RUN chmod +x /usr/local/bin/cloudflared /app/entrypoint.sh

EXPOSE 80

ENTRYPOINT ["/app/entrypoint.sh"]
