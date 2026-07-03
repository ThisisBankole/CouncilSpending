import { Container, getContainer } from "@cloudflare/containers";

type Env = {
  COUNCIL_API: DurableObjectNamespace<CouncilApi>;
  PG_TUNNEL_HOSTNAME: string;
  DB_CONNECTION_STRING: string;
  CF_ACCESS_CLIENT_ID: string;
  CF_ACCESS_CLIENT_SECRET: string;
  R2_ACCESS_KEY_ID: string;
  R2_SECRET_ACCESS_KEY: string;
};

export class CouncilApi extends Container<Env> {
  defaultPort = 80;
  // Generous idle window so the 02:00 UTC scrape cycle (woken by the 01:55
  // cron) runs to completion, including slow council sites
  sleepAfter = "4h";
  enableInternet = true;

  envVars = {
    ASPNETCORE_ENVIRONMENT: "Production",
    PG_TUNNEL_HOSTNAME: this.env.PG_TUNNEL_HOSTNAME,
    CF_ACCESS_CLIENT_ID: this.env.CF_ACCESS_CLIENT_ID,
    CF_ACCESS_CLIENT_SECRET: this.env.CF_ACCESS_CLIENT_SECRET,
    // .NET config via env: connection string points at the sidecar tunnel
    ConnectionStrings__Database: this.env.DB_CONNECTION_STRING,
    R2__AccessKeyId: this.env.R2_ACCESS_KEY_ID,
    R2__SecretAccessKey: this.env.R2_SECRET_ACCESS_KEY,
  };
}

export default {
  async fetch(request: Request, env: Env): Promise<Response> {
    const container = getContainer(env.COUNCIL_API, "singleton");
    return container.fetch(request);
  },

  async scheduled(_controller: ScheduledController, env: Env, ctx: ExecutionContext): Promise<void> {
    // 01:55 UTC: wake the container so the in-process schedulers
    // (ScraperBackgroundService, ContractFinderBackgroundService) are
    // running during their 02:00 window
    const container = getContainer(env.COUNCIL_API, "singleton");
    ctx.waitUntil(container.fetch(new Request("http://container/api/Councils")));
  },
} satisfies ExportedHandler<Env>;
