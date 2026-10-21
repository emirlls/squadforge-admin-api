# squadforge-admin-api

Halı saha ve futbol tutkunları için **ABP Framework 10.3 + PostgreSQL** üzerinde geliştirilmiş takım yönetimi modülü.
Bir kullanıcı takım kurar ve **teknik direktör** olur, arkadaşlarını davet linkiyle takıma çağırır, gerçek
dizilişlerle kadro kurar, takım arkadaşlarının **oylamasıyla** oyuncuların yetenek puanlarını belirler, rakip
teknik direktöre **müsabaka linki** göndererek maç ayarlar ve maç sonu anketleriyle iki takımın istatistiklerini çıkarır.

## İçindekiler

- [Özellikler](#özellikler)
- [Mimari](#mimari)
- [Altyapı](#altyapı)
- [Çalıştırma](#çalıştırma)
- [Örnek akış (HTTP)](#örnek-akış-http)
- [Gerçek zamanlı olaylar (SignalR)](#gerçek-zamanlı-olaylar-signalr)
- [Yetkiler](#yetkiler)
- [Hata kodları](#hata-kodları)
- [Testler ve migration](#testler-ve-migration)
- [Notlar](#notlar)

## Özellikler

| Alan | Ne yapar |
| --- | --- |
| **Takım** | İsim, kısa ad (KYS), forma renkleri, iç saha, açıklama. Kuran kişi teknik direktördür; rol devredilebilir. Takım görseli MinIO'ya yüklenir (PNG/JPEG/WEBP, en fazla 2 MB, dosya imzasıyla doğrulanır). |
| **Davet linki** | Teknik direktör süreli ve isteğe bağlı kullanım sınırlı link üretir (`/join/team/{token}`). Link anonim önizlenir (takım adı, logo, kadro sayısı), giriş yapan kullanıcı katılır. Kadro limiti ve forma numarası tekilliği domain kuralıdır. |
| **Mevki & oyuncu kartı** | 15 gerçek mevki (GK, CB, LB … CAM, RW, ST), birincil/ikincil mevki, tercih edilen ayak, forma numarası. Oyuncu kendi kartını, teknik direktör herkesinkini düzenler. |
| **Diziliş & kadro** | 5'e 5'ten 11'e 11'e 28 hazır diziliş (7'ye 7: 2-3-1, 3-2-1 …; 11'e 11: 4-4-2, 4-2-3-1, 3-5-2 …) saha koordinatlarıyla. Sürükle-bırak yerleştirme (iki oyuncu yer değiştirir), yedek kulübesi, kaptan, plan A / plan B. Diziliş değişince oyuncular aynı mevkiye, yoksa aynı hatta yerleşir; sığmayan yedeğe iner. |
| **Kadro önerisi** | "Bu akşam gelenler" için oylanmış yetenek puanlarına ve oyuncuların sevdiği mevkilere göre en iyi ilk 11'i **Macar algoritmasıyla** (optimal atama) önerir. |
| **Yetenek oylaması** | Teknik direktör seçtiği oyuncular için hız, bitiricilik, pas, dribbling, savunma, fizik, kondisyon, kalecilik oylaması açar. Takım arkadaşları 1-10 puan verir (kendine oy yok, oy pusulası anonim, kapanana kadar değiştirilebilir). Kapanınca ortalamalar oy sayısı ağırlıklı olarak oyuncunun puanına işlenir. Mevkiye göre FIFA tarzı **genel reyting** hesaplanır. |
| **Müsabaka** | Teknik direktör meydan okuma oluşturur, link rakip teknik direktöre gider; o da yönettiği bir takımla kabul eder. Saha, saat, süre ve notları iki teknik direktör de girebilir. Maç kadrosu (team sheet) dizilişten anlık görüntü olarak alınır; bir oyuncu iki takımda birden oynayamaz. Skor bir taraf girer, **diğer taraf onaylayınca** resmileşir (aynı skoru giren iki taraf otomatik tamamlanır). |
| **Maç sonu anketi** | Maçın oyuncusu, takımın en hızlısı, en hırslısı, en iyi kaleci … ya da tamamen özel başlıklı ödüller ve 1-10 maç performans puanı. Varsayılan adaylar maç kadrosu, varsayılan seçmenler o maçta oynayanlardır. |
| **İstatistik** | Takım: O-G-B-M, attığı/yediği gol, averaj, gol yemeden biten maçlar, puan, galibiyet yüzdesi, son 5 maç formu, ödül liderleri, oyuncu bazında maç sayısı / ilk 11 / ödül / maçın oyuncusu / ortalama maç puanı. Maç: iki tarafın kadrosu, takım gücü, ödülleri, oyuncu puanları ve aradaki maçların geçmişi. Redis'te önbelleklenir, ilgili olaylarla düşürülür. |
| **Gerçek zamanlı** | Kadro, diziliş, oylama (katılım sayısı dahil) ve maç değişiklikleri SignalR ile takımın tüm açık ekranlarına anında gider. |
| **Yerelleştirme** | Tüm hata mesajları ve enum etiketleri Türkçe / İngilizce (`Accept-Language`). |

## Mimari

ABP'nin katmanlı modül yapısı (DDD) kullanıldı; modül kendi başına başka bir ABP uygulamasına da eklenebilir.

```
src/
  SquadForge.Domain.Shared        enum'lar, sabitler, hata kodları, ETO'lar (dağıtık olaylar), yerelleştirme
  SquadForge.Domain               aggregate'ler, domain servisleri, repository arayüzleri, diziliş kataloğu,
                                  puanlama/oy sayma stratejileri, kadro öneri algoritması
  SquadForge.Application.Contracts DTO'lar (record), servis arayüzleri, FluentValidation, izinler
  SquadForge.Application          uygulama servisleri, mapper'lar, istatistik, Redis önbelleği,
                                  olay işleyicileri, oylama kapatma worker'ı
  SquadForge.EntityFrameworkCore  DbContext, entity konfigürasyonları (snake_case, squad_forge şeması), repository'ler
  SquadForge.HttpApi              controller'lar, SignalR hub, hata kodu -> HTTP durum eşlemesi
host/
  SquadForge.HttpApi.Host         çalıştırılabilir API: OpenIddict + Identity + Account, PostgreSQL,
                                  Redis, RabbitMQ, MinIO, Swagger, migration'lar
test/
  SquadForge.Domain.Tests         saf birim testleri (aggregate kuralları, algoritmalar)
  SquadForge.Application.Tests    SQLite in-memory üzerinde uçtan uca entegrasyon testleri
```

**Aggregate'ler ve sınırları**

| Aggregate | İçerik | Neden ayrı |
| --- | --- | --- |
| `Team` | `TeamMember`, `MemberSkillRating` | Kadro kuralları (limit, forma no, teknik direktör) tek tutarlılık sınırında. Puanlar takıma özel: aynı kişi iki farklı halı saha grubunda farklı puanlanabilir. |
| `TeamInvitation` | token, süre, kullanım sayısı | Token ile tüm takımlar arasında aranır; takımı kilitlemeden kullanılır. |
| `Lineup` | `LineupSlot`, `LineupSubstitute` | Bir takımın birden çok planı olabilir; maça kadro olarak verilir. |
| `Poll` | `PollQuestion`, `PollCandidate`, `PollQuestionResult` | Yetenek oylaması ve maç sonu anketi **tek bir oylama motoru**: soru tipi (`SkillRating`, `Award`, `PerformanceRating`) davranışı belirler. |
| `PollBallot` | `PollAnswer` | Her seçmenin pusulası ayrı aggregate: aynı anda oy veren 15 kişi anketi kilitlemez (optimistic concurrency çakışması olmaz). Sonuçlar DB'de toplanır. |
| `Match` | `MatchParticipant` | Maç kadrosu isim/numara anlık görüntüsüdür; oyuncu takımdan ayrılsa da geçmiş bozulmaz. |

**Uygulanan prensipler**

- *Zengin domain modeli*: tüm durum değişiklikleri aggregate metotlarıyla, `private set` ile; kurallar `BusinessException` + kodla anlatılır. Başka aggregate gerektiren kurallar `*Manager` domain servislerinde; bu metotlar `internal` olduğu için manager atlanamaz.
- *Açık/Kapalı*: yeni diziliş `SquadForgeFormationOptions`, yeni soru tipi yeni bir `IPollQuestionTallyStrategy`, farklı puan birleştirme `ISkillRatingAggregationStrategy`, farklı mevki ağırlıkları `IPositionRatingWeightProvider` ile eklenir; mevcut kod değişmez.
- *Bağımlılıkların tersine çevrilmesi*: uygulama katmanı yalnızca `ISquadForgeRealtimeNotifier`, `IBlobContainer<TeamLogoContainer>`, `IAbpDistributedLock`, `IDistributedCache` soyutlamalarını bilir; SignalR / MinIO / Redis bağlantısı host'ta yapılır. Repository'ler `ISquadForgeDbContext`'e bağlıdır, host tek bir DbContext ile modülün context'ini değiştirir.
- *Nihai tutarlılık*: oyuncu takımdan ayrılınca diziliş temizliği, önbellek düşürme ve canlı bildirimler dağıtık olaylarla (RabbitMQ) yapılır.
- *İki katmanlı yetki*: ABP izinleri bir kullanıcının bir işlemi **hiç** yapıp yapamayacağını belirler (bkz. [Yetkiler](#yetkiler));
  belirli bir takımda kimin yapabileceğini (teknik direktör / oyuncu / üye) domain kuralları belirler.

## Altyapı

| Bileşen | Kullanım |
| --- | --- |
| **PostgreSQL** | Tüm veriler, tüm tablo/kolon/index adları snake_case. Modül tabloları `squad_forge` şemasında (`team_members.team_id`); ABP modül tabloları "Abp" öneki olmadan `public` şemasında: `users`, `roles`, `permission_grants`, `settings`, `event_outbox`, `openiddict_tokens` … (`AbpModuleTableNames`). |
| **Redis** | ABP dağıtık önbellek (takım istatistikleri, OpenIddict, izinler), dağıtık kilit (oylama kapatma worker'ı ve outbox/inbox işlemcileri birden fazla instance'ta bir kez çalışır), SignalR backplane, Data Protection anahtarları. |
| **RabbitMQ** | ABP dağıtık olay veriyolu, PostgreSQL üzerinde transactional outbox/inbox ile. Olay adları `SquadForge.Team.MemberJoined`, `SquadForge.Match.Completed` … (`EventConstants`). |
| **MinIO** | Takım logoları (`team-logos` bucket'ı otomatik oluşturulur). Her yüklemede yeni nesne adı; eski dosya işlem commit olduktan sonra silinir. |
| **SignalR (WebSocket)** | `/signalr-hubs/squad-forge` |
| **OpenIddict** | Şifre (password) ve refresh token akışı; kayıt için ABP Account modülü. |

## Çalıştırma

Gereksinimler: .NET 10 SDK, Docker.

```bash
docker compose up -d
```

```bash
dotnet run --project host/SquadForge.HttpApi.Host
```

- Swagger: <http://localhost:44380/swagger> — *Authorize* düğmesinden kullanıcı adı/şifreyle giriş yapılabilir (istemci: `SquadForge_Swagger`).
- Açılışta migration'lar uygulanır ve seed çalışır (`Database:MigrateOnStartup`). Varsayılan yönetici: `admin` / `1q2w3E*` (`Seed:*`).
- RabbitMQ paneli: <http://localhost:15672> (guest/guest), MinIO konsolu: <http://localhost:9001> (squadforge / squadforge-secret).
- API'yi de container'da çalıştırmak için: `docker compose --profile app up -d --build`.

Önemli ayarlar (`appsettings.json`):

| Anahtar | Açıklama |
| --- | --- |
| `SquadForge:Links:ClientAppUrl` | Davet linklerinin açılacağı istemci uygulama (`/join/team/{token}`, `/join/match/{token}`); varsayılan `http://localhost:5173` (squadforge-ui). |
| `SquadForge:Links:ApiBaseUrl` | Logo URL'lerinin taban adresi. |
| `AuthServer:UseDevelopmentCertificate` | Üretimde `false` yapıp `CertificatePath` / `CertificatePassPhrase` ile `.pfx` verin. |
| `Settings:SquadForge.*` | Kadro limiti, bir kullanıcının yönetebileceği takım sayısı, davet ve oylama süreleri, puanın işlenmesi için gereken en az oy (`SquadForgeSettings`). |

## Örnek akış (HTTP)

```bash
# 1) Kayıt ve giriş
curl -X POST http://localhost:44380/api/account/register -H "Content-Type: application/json" \
  -d '{"userName":"arda","emailAddress":"arda@example.com","password":"1q2w3E*","appName":"SquadForge"}'

curl -X POST http://localhost:44380/connect/token \
  -d "grant_type=password&client_id=SquadForge_App&username=arda&password=1q2w3E*&scope=SquadForge offline_access"
```

| Adım | Kim | Endpoint |
| --- | --- | --- |
| Takım kur | herkes | `POST /api/squad-forge/teams` |
| Logo yükle (multipart `file`) | TD | `POST /api/squad-forge/teams/{id}/logo` |
| Davet linki üret | TD | `POST /api/squad-forge/teams/{teamId}/invitations` |
| Linki önizle (anonim) / katıl | arkadaş | `GET /api/squad-forge/team-invitations/{token}` · `POST …/{token}/accept` |
| Oyuncu kartı | oyuncu / TD | `PUT /api/squad-forge/teams/{id}/members/{memberId}` |
| Dizilişleri listele | herkes | `GET /api/squad-forge/lookups/formations?format=7` |
| Kadro oluştur / dizilişi kur / oyuncu taşı | TD | `POST …/teams/{teamId}/lineups` · `PUT …/lineups/{id}` · `PUT …/lineups/{id}/slots/{index}` |
| Kadro önerisi | TD | `POST …/teams/{teamId}/lineups/suggestions` |
| Yetenek oylaması aç | TD | `POST …/teams/{teamId}/polls/skill-assessments` |
| Oy ver / değiştir | takım | `PUT /api/squad-forge/polls/{pollId}/ballot` |
| Kapat (sonuçlar, puanlar işlenir) | TD | `POST /api/squad-forge/polls/{pollId}/close` |
| Maç daveti oluştur | TD | `POST /api/squad-forge/matches` |
| Daveti önizle / kabul et | rakip TD | `GET /api/squad-forge/matches/invitations/{token}` · `POST …/accept` |
| Saha, saat | iki TD | `PUT /api/squad-forge/matches/{id}/details` |
| Maç kadrosu | iki TD | `PUT /api/squad-forge/matches/{id}/team-sheet` |
| Skor gir / onayla | iki TD | `POST …/matches/{id}/result` · `POST …/result/confirm` |
| Maç sonu anketi | TD | `POST /api/squad-forge/matches/{matchId}/polls` |
| İstatistik | takım | `GET …/teams/{teamId}/statistics` · `GET …/matches/{matchId}/statistics` |

## Gerçek zamanlı olaylar (SignalR)

Bağlantı: `/signalr-hubs/squad-forge?access_token={token}`. Bağlanınca kullanıcı tüm takımlarının grubuna otomatik
eklenir; yeni katıldığı takım için `JoinTeam(teamId)` çağrılır.

| Sunucu → istemci metodu | Ne zaman |
| --- | --- |
| `TeamUpdated`, `MemberJoined`, `MemberLeft` | Takım profili / kadro değişti (çıkarılan oyuncuya doğrudan da gider) |
| `LineupChanged` | Diziliş güncellendi / silindi |
| `PollOpened`, `PollBallotSubmitted`, `PollClosed` | Oylama açıldı, katılım sayısı değişti, sonuçlandı |
| `MatchScheduled`, `MatchUpdated`, `MatchResultProposed`, `MatchCompleted`, `MatchCancelled` | İki takıma da gider |

## Yetkiler

Her özellik ayrı bir izin grubudur; `Default` (görüntüleme) üst izindir, işlem izinleri onun altındadır. Her app
service metodu ve controller aksiyonu bir izinle korunur; anonim olanlar (davet önizleme, takım logosu, lookup'lar)
açıkça `[AllowAnonymous]` işaretlidir. Testler her uç noktanın tanımlı bir izin taşıdığını doğrular.

| Grup | İzinler |
| --- | --- |
| `SquadForge.Teams` | `Default`, `Create`, `Update`, `Delete`, `ManageMembers`, `ViewAll` (yönetici) |
| `SquadForge.TeamInvitations` | `Default`, `Create`, `Delete`, `Accept` |
| `SquadForge.Lineups` | `Default`, `Create`, `Update`, `Delete`, `Suggest` |
| `SquadForge.Polls` | `Default`, `Create`, `Vote`, `Manage` |
| `SquadForge.Matches` | `Default`, `Create`, `Accept`, `Update`, `Result`, `Cancel` |
| `SquadForge.Statistics` | `Default` |

Seed iki rol hazırlar: kendi kaydolan her kullanıcıya otomatik verilen **`player`** rolü (varsayılan rol; `ViewAll`
dışındaki tüm SquadForge izinleri) ve ABP'nin tüm izinleri verdiği **`admin`** rolü.

### Platform yönetimi (kullanıcı, rol, izin)

Host, ABP Identity ve Permission Management modüllerinin uygulama ve HTTP katmanlarını da içerir. Bu uçlar ABP'nin
`AbpIdentity.*` izinleriyle korunur; bu izinler yalnızca `admin` rolündedir, `player` rolünde yoktur.

| Uç nokta | İzin |
| --- | --- |
| `GET/POST/PUT/DELETE /api/identity/users`, `/api/identity/users/{id}/roles`, `/api/identity/users/assignable-roles` | `AbpIdentity.Users` (+ `Create`, `Update`, `Update.ManageRoles`, `Delete`) |
| `GET/POST/PUT/DELETE /api/identity/roles`, `/api/identity/roles/all` | `AbpIdentity.Roles` (+ `Create`, `Update`, `Delete`) |
| `GET/PUT /api/permission-management/permissions?providerName=R&providerKey={rol}` | `AbpIdentity.Roles.ManagePermissions` |
| `GET/PUT /api/permission-management/permissions?providerName=U&providerKey={kullanıcı id}` | `AbpIdentity.Users.ManagePermissions` |

## Hata kodları

İş kuralı hataları `SquadForge:{Alan}:{No}` kodu ve yerelleştirilmiş mesajla döner (ör. `SquadForge:Team:002` —
*Bu işlemi yalnızca takımın teknik direktörü yapabilir.*). HTTP durumları `SquadForgeHttpStatusCodes` içinde:
yetki **403**, bilinmeyen link **404**, süresi dolmuş / kullanılmış link **410**, duruma aykırı işlem **409**,
büyük dosya **413**, geri kalan doğrulama hataları **400**.

## Testler ve migration

```bash
dotnet test SquadForge.slnx
```

96 test: 60 domain birim testi + 36 SQLite entegrasyon testi (davet, kadro, oylama, uçtan uca maç ve istatistik,
her uç noktanın izin kapsamı ve izinlerin TR/EN yerelleştirmesi).

```bash
dotnet tool restore
```

```bash
dotnet ef migrations add <Ad> --project host/SquadForge.HttpApi.Host --context SquadForgeHttpApiHostDbContext --output-dir Migrations
```

## Notlar

- MinIO artık Docker Hub'da topluluk imajı yayımlamıyor; `docker-compose.yml` kaynaktan derlenen `cgr.dev/chainguard/minio` imajını kullanır.
- Yerelde veritabanını sıfırlarsanız Redis'i de temizleyin (`docker exec squadforge-redis-1 redis-cli FLUSHALL`); aksi halde önbellekteki eski OpenIddict kayıtları seed'in istemcileri yeniden oluşturmasını engeller.
- Dağıtık olaylar **transactional outbox/inbox** ile güvenceye alınır: olay, onu doğuran değişiklikle aynı
  transaction'da `event_outbox` tablosuna yazılır ve arka plan göndericisi RabbitMQ'ya aktarır; gelen olaylar
  önce `event_inbox`'a kaydedilip bir kez işlenir. Commit ile yayın arasında uygulama çökse de canlı bildirim,
  önbellek düşürme ve kadro temizliği kaybolmaz. Gönderici ve işleyici Redis kilidiyle tek instance'ta çalışır.
