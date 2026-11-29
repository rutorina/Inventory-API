# RutInventory

A warehouse inventory tracker: keep a catalogue of items and storage locations,
and track how much of each item is stored where. Stock comes in through
**receiving** and moves between locations through **transfers**, with the API
enforcing the rules (no negative stock, no duplicate SKUs, no deleting a
location that still holds stock).

**Live demo:** https://rutinventory.vercel.app

> Hosted on free tiers. The API sleeps after 15 minutes without traffic,
> so the first load can take up to a minute.

<img width="683" height="745" alt="image" src="https://github.com/user-attachments/assets/95b1fbd7-7cbe-4fc6-b8e1-7ca0e9be6710" />


## Tech stack

| Layer    | Tech                                                   |
| -------- | ------------------------------------------------------ |
| Frontend | React 19, React Router, Tailwind CSS v4, Vite          |
| Backend  | ASP.NET Core minimal API (.NET 10), Entity Framework Core |
| Database | PostgreSQL                                             |
| Hosting  | Vercel (frontend), Render via Docker (API), Neon (database) |

## Screenshots

| Items | Item details | Transfer |
| ----- | ------------ | -------- |
| <img width="1129" height="404" alt="image" src="https://github.com/user-attachments/assets/6a1285c9-b50d-4ae0-8c52-f5b6d32d0f6b" />
 | <img width="1128" height="685" alt="image" src="https://github.com/user-attachments/assets/36eb6d5d-07ad-4790-a63f-4dccde2abd47" />
 | <img width="1125" height="692" alt="image" src="https://github.com/user-attachments/assets/ad052fa5-6dcc-41c0-808a-3930497389b7" />

 ## Planned

- Authentication (ASP.NET Core Identity + JWT)
- Dashboard: totals, stock per location, low-stock alerts
- Movement history for every receive and transfer
- Search and filtering on lists
- TypeScript
