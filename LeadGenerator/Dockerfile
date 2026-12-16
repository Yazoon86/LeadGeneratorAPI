# Build stage
FROM https://microsoft.com AS build
WORKDIR /src
COPY . .
RUN dotnet publish "LeadGeneratorAPI.csproj" -c Release -o /app

# Runtime stage
FROM https://microsoft.com
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

ENTRYPOINT ["dotnet", "LeadGeneratorAPI.dll"]
