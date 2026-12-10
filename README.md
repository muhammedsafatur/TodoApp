# TodoApp API

.NET 8, ASP.NET Core, Entity Framework Core ve SQL Server ile yazılmış görev API’si. Kullanıcı kaydı ve oturum açma, kategori ve öncelikli görev yönetimi içerir. Bu depo bir geliştirme projesi; üretime hazır erişim ve yetkilendirme denetimi tamamlanmış değildir. Yerel SQL Server’da örnek veri kullanın.

## Yerel kurulum

1. .NET 8 SDK ve yerel SQL Server hazırlayın.
2. SQL Server bağlantı bilgisini ve kendinize ait JWT anahtarını depo dışından verin. Örneğin Bash’te:

   ```bash
   export ConnectionStrings__DefaultConnection='Server=localhost,1433;Database=TodoAppDev;User Id=<yerel-kullanici>;Password=<yerel-parola>;TrustServerCertificate=True'
   export TokenOption__SecurityKey='<yerel-gelistirme-icin-rastgele-uzun-bir-anahtar>'
   ```

3. EF CLI’nin .NET 8 sürümü kuruluysa göçleri **yerel geliştirme veritabanına** uygulayın:

   ```bash
   dotnet restore TodoApp.sln
   dotnet ef database update --project Todo.Data/Repository.csproj --startup-project Todo.WebApi/WebApi.csproj
   dotnet run --project Todo.WebApi/WebApi.csproj --launch-profile http
   ```

4. HTTP geliştirme profili Swagger’ı `http://localhost:5150/swagger` adresinde açar.

## Örnek yollar

| Yöntem | Yol | Açıklama |
| --- | --- | --- |
| POST | `/api/users/create` | Kullanıcı kaydı |
| POST | `/api/users/login` | JWT ile oturum açma |
| POST | `/api/todo/add` | Görev ekleme |
| GET | `/api/todo/getbyid/{id}` | Görevi kimliğiyle getirme |
| GET | `/api/todo/getall` | Görevler; mevcut denetleyici User rolü ister |
| PUT | `/api/todo/update` | Görev güncelleme |
| GET | `/api/todo/ownpost` | Mevcut kullanıcı bağlamıyla görev sorgusu |

Bu liste mevcut rotaları özetler; Swagger’daki istek modelleri ve uygulamanın geçerli yetki kontrolleri esas alınmalıdır. Hatırlatma veya dosya yükleme API’si bu depoda desteklenen özellik olarak doğrulanmış değildir.

## Test

```bash
dotnet test Service.Test/Service.Test.csproj
```

NUnit testleri servis davranışını ve tek JSON hata yanıtının HTTP durumuyla eşleşmesini denetler. Bunlar SQL Server veya gerçek uçtan uca oturum açma testi değildir.

Lisans: [MIT](LICENSE.txt).
