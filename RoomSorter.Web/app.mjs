import { open } from "./browser/RoomSorter.Web.mjs";

const app = await open();
document.querySelector("#loading")?.remove();
app.start();

addEventListener("pagehide", async () => {
  app.stop();
  await app.close();
});
