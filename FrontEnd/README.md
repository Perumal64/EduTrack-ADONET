# EduTrack — AngularJS frontend (ADO.NET edition)

## Install locally
Place this FrontEnd folder beside the EduTrack.ADONET.API project directory (not inside it). Stop Visual Studio debugging. In FrontEnd run `npm install` and `npm run build`. This copies source plus only the required AngularJS runtime scripts into `EduTrack.ADONET.API/wwwroot/edutrack`; it does not edit C#, SQL or secrets. Existing unrelated wwwroot files are preserved.

In Program.cs add `app.UseDefaultFiles();` followed by `app.UseStaticFiles();` immediately after `app.UseHttpsRedirection();` and before authentication/authorization. Remove the existing development `app.MapGet("/", () => Results.Redirect("/swagger"))...` redirect and replace it outside the Development block with `app.MapGet("/", () => Results.Redirect("/edutrack/")).ExcludeFromDescription();` before app.Run(). Keep MapOpenApi, UseSwaggerUI, JWT and all DI unchanged. Set https launch profile launchUrl to `edutrack/` if desired. Run F5 and open https://localhost:7100/edutrack/. Swagger remains at /swagger. The API uses same-origin /api URLs; use the site root when deploying locally, not an IIS virtual application subpath.

## Working with the code
Edit files under src, then rerun npm run build and refresh the browser. `app/app.js` defines routes; `services/api.js` wraps $http; `services/session.js` stores token/profile in sessionStorage; `interceptors/jwt.js` attaches the JWT and clears expired sessions; controllers map forms to REST calls; views and styles implement the UI. No fake data or external CDN is required. SessionStorage is a learning-project choice, accessible to JavaScript; never share JWTs. AngularJS is end-of-life and not recommended for new production systems.

## Test manually
Sign in with your existing Teacher and Student demo accounts. Verify dashboard, course create/read/update/delete, resource create/read/update/delete, filters and profile. Verify students have no write controls and the API still rejects write requests. Test invalid credentials, duplicate registration, invalid resource URL, logout, and browser refresh. Create temporary test records when testing deletion; deleting a course cascades to resources.

## Frontend unit tests
Run `npm test` from FrontEnd with Chrome installed. If needed set CHROME_BIN to the path of your Chrome executable. Six included Jasmine specs cover HTTP success/failure/filtering, JWT attachment, real course view visibility and teacher creation. Tests use mocks, not the real SQL Server. These specs and frontend integration have not been executed against your Windows setup; confirm results before submission.
