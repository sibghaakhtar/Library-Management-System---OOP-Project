# Supabase setup (3 steps)

1. **Create the tables + data**
   Supabase dashboard -> SQL Editor -> New query -> paste `DataBase/supabase_setup.sql` -> Run.
   (It drops and recreates the library tables, so every run starts clean.)

2. **Put your database password in the connection string**
   Open `Library-Management-System/App.config` and replace `YOUR_SUPABASE_PASSWORD`
   with your Supabase database password (letters and numbers only).
   Do not push that file to GitHub with the real password in it.

3. **Open `Library-Management-System/LibraryManagementSystem.sln` in Visual Studio**
   and press F5. If NuGet asks, let it restore packages.

Logins created by the script
- Staff:  admin@library.local   / Admin12345
- Member: member@library.local  / Member12345

If something fails, the error is written to `%LocalAppData%\LibraryManagementSystem\errors.log`.
