# SQL Server Connection Troubleshooting Guide

## ✅ **Configuration Fixed**

Your configuration has been updated:

1. ✅ **Removed old commented connection string** from `appsettings.json`
2. ✅ **Connection string secured** in User Secrets
3. ✅ **Using localhost** instead of computer name for better reliability
4. ✅ **All migrations cleaned up and renamed**
5. ✅ **Database successfully updated**

---

## ✅ **Issue Resolved**

**Previous Error:** "Instance failure" when trying to connect to `B71-0002\\SQLEXPRESS`

**Solution:** Updated connection string to use `localhost\\SQLEXPRESS` in User Secrets, which is more reliable than using the computer name.

---

## ?? **Solutions to Try**

### **Solution 1: Start SQL Server Service**

```powershell
# Option A: Using Command Prompt (Run as Administrator)
net start "MSSQL$SQLEXPRESS"

# Option B: Using Services
# Press Win + R, type: services.msc
# Find "SQL Server (SQLEXPRESS)"
# Right-click ? Start
```

---

### **Solution 2: Verify SQL Server Instance Name**

Your connection string uses: `B71-0002\\SQLEXPRESS`

**Check if this is correct:**

1. Open **SQL Server Configuration Manager**
2. Expand **SQL Server Services**
3. Look for your instance name

**Common instance names:**
- `SQLEXPRESS` (default)
- `MSSQLSERVER` (default named instance)
- Custom instance name

**If your instance is different, update User Secrets:**

```bash
# For default instance (MSSQLSERVER)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=B71-0002;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;" --project StaffEdge.csproj

# For SQLEXPRESS (current)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=B71-0002\\SQLEXPRESS;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;" --project StaffEdge.csproj

# For localhost
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;" --project StaffEdge.csproj

# For (localdb) - LocalDB
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;" --project StaffEdge.csproj
```

---

### **Solution 3: Enable TCP/IP for SQL Server**

1. Open **SQL Server Configuration Manager**
2. Expand **SQL Server Network Configuration**
3. Click **Protocols for SQLEXPRESS**
4. Right-click **TCP/IP** ? **Enable**
5. Restart SQL Server service

---

### **Solution 4: Check Windows Authentication**

Your connection uses `Trusted_Connection=True` (Windows Authentication)

**Verify:**
1. Open **SQL Server Management Studio (SSMS)**
2. Try connecting with:
   - Server: `B71-0002\SQLEXPRESS`
   - Authentication: **Windows Authentication**

**If connection fails in SSMS:**
- Your instance name might be wrong
- SQL Server might not be running
- Windows Authentication might not be enabled

---

### **Solution 5: Use SQL Server Authentication**

If Windows Authentication doesn't work, use SQL Authentication:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=B71-0002\\SQLEXPRESS;Database=StaffEdge;User Id=sa;Password=YourPassword;TrustServerCertificate=True;" --project StaffEdge.csproj
```

---

### **Solution 6: Firewall Configuration**

```powershell
# Allow SQL Server through firewall
netsh advfirewall firewall add rule name="SQL Server" dir=in action=allow program="C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\Binn\sqlservr.exe" enable=yes
```

---

## ?? **Test Your Connection**

### **Method 1: Using SSMS**

1. Open **SQL Server Management Studio**
2. Server name: `B71-0002\SQLEXPRESS`
3. Authentication: **Windows Authentication**
4. Click **Connect**

? If successful ? SQL Server is running  
? If failed ? Check instance name or service status

---

### **Method 2: Using PowerShell**

```powershell
# Test SQL Server connection
$connectionString = "Server=B71-0002\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)

try {
    $connection.Open()
    Write-Host "? Connection Successful!" -ForegroundColor Green
    $connection.Close()
} catch {
    Write-Host "? Connection Failed: $_" -ForegroundColor Red
}
```

---

### **Method 3: Using sqlcmd**

```cmd
sqlcmd -S B71-0002\SQLEXPRESS -E

# If successful, you'll see:
# 1>
```

---

## ✅ **Database Migrations Applied**

### **All Migrations Successfully Applied:**

```bash
dotnet ef database update --project src/StaffEdge.DAL/StaffEdge.DAL.csproj --startup-project StaffEdge.csproj
```

✅ All migrations have been applied, including:
1. `RenamePasswordToPasswordHashAndCleanupUser`
2. `AddUserDepartmentRelationshipAndRenameDepartments`
3. `AddPerformanceIndexes`

**Note:** Migration history was synchronized with renamed migrations to match the cleaned-up code.

---

## ?? **Verify Your Current Setup**

### **Check User Secrets:**

```bash
dotnet user-secrets list --project StaffEdge.csproj
```

**Current configuration:**
```
ConnectionStrings:DefaultConnection = Server=localhost\SQLEXPRESS;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;
Jwt:Key = YourSuperSecureRandomGeneratedKey32CharactersMinimumForHMACSHA256Security
Jwt:Issuer = StaffEdgeAPI
Jwt:Audience = StaffEdgeClient
```

**Note:** Using `localhost` instead of computer name for better reliability.

---

## ✅ **Quick Checklist**

- [x] SQL Server service is running
- [x] Instance name is correct (`localhost\SQLEXPRESS`)
- [x] TCP/IP protocol is enabled
- [x] Windows Authentication is enabled
- [x] Firewall allows SQL Server
- [x] Can connect via SSMS
- [x] User Secrets configured correctly
- [x] All migrations applied successfully

---

## ?? **Still Having Issues?**

### **Alternative: Use LocalDB**

If you can't fix the current instance, use LocalDB instead:

```bash
# Install LocalDB if not installed
# Download from: https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb

# Update connection string
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;" --project StaffEdge.csproj

# Apply migrations
dotnet ef database update --project src/StaffEdge.DAL/StaffEdge.DAL.csproj --startup-project StaffEdge.csproj
```

---

## ?? **Your Connection String Format**

### **Current Configuration:**
```
Server=localhost\SQLEXPRESS
Database=StaffEdge
Trusted_Connection=True
TrustServerCertificate=True
```

### **Alternative Formats:**

**Named Instance:**
```
Server=ComputerName\\InstanceName;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;
```

**Default Instance:**
```
Server=ComputerName;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;
```

**SQL Authentication:**
```
Server=ComputerName\\InstanceName;Database=StaffEdge;User Id=sa;Password=YourPassword;TrustServerCertificate=True;
```

**LocalDB:**
```
Server=(localdb)\\mssqllocaldb;Database=StaffEdge;Trusted_Connection=True;TrustServerCertificate=True;
```

---

## ?? **Next Steps**

1. **Start SQL Server** using one of the methods above
2. **Verify connection** using SSMS or PowerShell
3. **Apply migrations** once connected
4. **Run your application**

---

**✅ All migrations have been successfully applied!** 

**Current Status:**
- ✅ Connection string updated to use `localhost\SQLEXPRESS`
- ✅ All migrations cleaned up and renamed
- ✅ Database schema synchronized
- ✅ Performance indexes created
- ✅ Ready for development
