# SquadForge sunucu rehberi

Canlı sunucuya bağlanmak, durumu izlemek, veritabanı ve diğer servislere bakmak, yeni sürüm dağıtmak ve bir sorun
olduğunda ne yapacağını anlatan komutlar. Komutların çoğu tek satır; her birinin ne yaptığı yanında yazıyor.

> Bu dosyada parola yok. Parolalar yalnızca sunucudaki `/opt/squadforge/.env` dosyasında durur; nasıl
> görüleceği [Parolaları görmek](#parolaları-görmek) bölümünde.

## İçindekiler

1. [Adresler ve bağlantı bilgileri](#1-adresler-ve-bağlantı-bilgileri)
2. [Sunucuya bağlanmak](#2-sunucuya-bağlanmak)
3. [Durumu izlemek](#3-durumu-izlemek)
4. [Loglar](#4-loglar)
5. [Servisleri yönetmek](#5-servisleri-yönetmek)
6. [Veritabanı, Redis ve RabbitMQ](#6-veritabanı-redis-ve-rabbitmq)
7. [Yeni sürüm dağıtmak](#7-yeni-sürüm-dağıtmak)
8. [Geri dönmek (rollback)](#8-geri-dönmek-rollback)
9. [Yedekler](#9-yedekler)
10. [Bakım işleri](#10-bakım-işleri)
11. [Bir sorun olduğunda](#11-bir-sorun-olduğunda)

---

## 1. Adresler ve bağlantı bilgileri

| Ne | Adres |
| --- | --- |
| Site | https://squadforge.com.tr |
| API | https://api.squadforge.com.tr |
| Sağlık kontrolü | https://api.squadforge.com.tr/health (`Healthy` yazmalı) |
| Sunucu | `104.249.19.44` (Vulut VDS) |
| SSH portu | `25416` (22 değil) |
| SSH kullanıcısı | `sfadmin` (root ve parolayla giriş kapalı) |
| SSH anahtarı | bu bilgisayarda `~/.ssh/squadforge_vulut_ed25519` |

Sunucunun içindeki servisler internete kapalıdır. Docker'ın iç ağında birbirlerini servis adıyla görürler;
bir kısmı ayrıca yalnızca sunucunun kendi içinden (`127.0.0.1`) erişilebilecek şekilde açıktır, sen de onlara
[SSH tüneliyle](#grafik-araçlarla-ssh-tüneliyle) bağlanırsın:

| Servis | İç ağdaki adresi | Sunucunun içinden | Ne işe yarar |
| --- | --- | --- | --- |
| API | `api:8080` | `127.0.0.1:8080` | nginx istekleri buraya iletir |
| PostgreSQL | `postgres:5432` | `127.0.0.1:5432` | ana veritabanı, adı `squadforge` |
| Redis | `redis:6379` | `127.0.0.1:6379` | önbellek, kilitler, canlı güncellemeler, oturum anahtarları |
| RabbitMQ | `rabbitmq:5672` | yalnızca web paneli: `127.0.0.1:15672` | uygulama içi olay kuyruğu |

Sunucudaki önemli klasörler:

| Yol | İçerik |
| --- | --- |
| `/opt/squadforge/compose.yml` | tüm servislerin tanımı |
| `/opt/squadforge/.env` | parolalar ve SMTP ayarları (yalnızca root okuyabilir) |
| `/opt/squadforge/backups/` | günlük ve haftalık yedekler |
| `/opt/squadforge/data/blobs/` | takım logoları |
| `/var/www/squadforge/current` | yayındaki web arayüzü |
| `/var/log/nginx/squadforge-*.log` | gelen istek logları |

## 2. Sunucuya bağlanmak

```bash
ssh -p 25416 -i ~/.ssh/squadforge_vulut_ed25519 sfadmin@104.249.19.44
```
Sunucuda bir komut satırı açar. Çıkmak için `exit` yaz.

```bash
cd /opt/squadforge
```
Uygulamanın klasörüne geçer. Aşağıdaki `docker compose` komutlarının hepsi bu klasörde çalıştırılır; ayar
dosyalarını oradan kendisi bulur.

`sudo` ile başlayan komutlar yönetici yetkisiyle çalışır; `sfadmin` parolasız sudo kullanabilir.

> Sunucuya şu an yalnızca bu bilgisayardaki anahtarla girilebilir. Anahtar kaybolursa tek yol Vulut panelindeki
> web konsoludur (root parolasıyla).

## 3. Durumu izlemek

Kendi bilgisayarından, backend repo klasöründe (Git Bash):

```bash
bash deploy/deploy.sh status
```
Container'ların durumunu, sağlık kontrolünü, yayındaki web sürümünü, RAM ve disk kullanımını tek seferde gösterir.

Sunucunun içinde:

```bash
cd /opt/squadforge && sudo docker compose ps
```
Dört servisin (api, postgres, redis, rabbitmq) çalışıp çalışmadığını gösterir. Hepsinde `Up ... (healthy)` görmelisin.

```bash
sudo docker stats --no-stream
```
Her container'ın o anki CPU ve RAM kullanımını bir kez listeler. `--no-stream` olmadan canlı güncellenir
(`Ctrl+C` ile çıkılır).

```bash
htop
```
Sunucunun genel CPU, RAM ve işlem listesini canlı gösterir. Çıkmak için `q`.

```bash
free -h
```
Toplam, kullanılan ve boş RAM ile swap'i gösterir.

```bash
df -h /
```
Diskte ne kadar yer kaldığını gösterir. `Use%` %80'i geçerse temizlik zamanıdır ([Bakım işleri](#10-bakım-işleri)).

```bash
curl -s http://127.0.0.1:8080/health
```
API'nin sağlık kontrolünü sunucunun içinden çağırır. `Healthy` veritabanının ve Redis'in erişilebilir olduğunu söyler.

```bash
sudo squadforge-bootstrap status
```
Sunucu kurulumunun özetini verir: işletim sistemi, swap, SSH ayarları, güvenlik duvarı kuralları, fail2ban,
otomatik güncellemeler ve Docker sürümü.

## 4. Loglar

```bash
sudo docker logs -f --tail 100 squadforge-api-1
```
API'nin son 100 log satırını gösterir ve yenilerini canlı akıtır. Çıkmak için `Ctrl+C`.

```bash
sudo docker logs --since 1h squadforge-api-1 2>&1 | grep -E "\[(WRN|ERR|FTL)\]"
```
Son bir saatteki uyarı ve hataları süzer. `1h` yerine `30m`, `1d` gibi değerler kullanılabilir.

```bash
sudo docker logs --tail 50 squadforge-postgres-1
```
Veritabanının loglarını gösterir. Aynı komut `squadforge-redis-1` ve `squadforge-rabbitmq-1` için de çalışır.

```bash
sudo tail -f /var/log/nginx/squadforge-api.access.log
```
API'ye gelen istekleri canlı gösterir (ziyaretçinin gerçek IP'si, adres, durum kodu, süre). Web arayüzü için
dosya adı `squadforge-web.access.log`. Güvenlik için adreslerin `?` sonrası (sorgu kısmı) loglanmaz.

```bash
sudo tail -50 /var/log/nginx/error.log
```
nginx hatalarını gösterir. Hız sınırına takılan istekler burada `limiting requests` olarak görünür.

## 5. Servisleri yönetmek

```bash
cd /opt/squadforge && sudo docker compose restart api
```
Yalnızca API'yi yeniden başlatır (birkaç saniye kesinti). Veri kaybı olmaz.

```bash
cd /opt/squadforge && sudo docker compose up -d api
```
`.env` dosyasındaki bir ayar değiştiyse API'yi yeni ayarlarla yeniden oluşturur. `restart` eski ayarlarla
başlatır; ayar değişikliğinde bu komut kullanılır.

```bash
cd /opt/squadforge && sudo docker compose up -d
```
Tüm servisleri tanımlarına göre ayağa kaldırır; çalışanlara dokunmaz, duranları başlatır.

```bash
sudo systemctl reload nginx
```
nginx ayarlarını kesintisiz yeniden yükler. Önce `sudo nginx -t` ile ayarların geçerli olduğunu kontrol et.

```bash
sudo reboot
```
Sunucuyu yeniden başlatır. Tüm servisler ve nginx açılışta kendiliğinden kalkar; yaklaşık 30 saniye sürer.

> **Asla `docker compose down -v` çalıştırma.** `-v` veritabanı, Redis ve RabbitMQ verilerinin tutulduğu
> volume'leri siler; tüm kullanıcılar, takımlar ve maçlar kaybolur.

## 6. Veritabanı, Redis ve RabbitMQ

### Komut satırından (şu an çalışır)

```bash
sudo docker exec -it squadforge-postgres-1 psql -U squadforge -d squadforge
```
Veritabanına SQL komut satırıyla bağlanır. İçeride işe yarayanlar:

| Komut | Ne yapar |
| --- | --- |
| `\dt` | kullanıcı, rol, yetki gibi ABP tablolarını listeler (`public` şeması) |
| `\dt squad_forge.*` | takım, maç, diziliş, anket tablolarını listeler (`squad_forge` şeması) |
| `\d users` | `users` tablosunun sütunlarını gösterir |
| `SELECT user_name, email, email_confirmed FROM users;` | kullanıcıları listeler |
| `SELECT count(*) FROM squad_forge.teams;` | takım sayısını verir |
| `\q` | çıkar |

Tablo adları küçük harf ve alt çizgilidir. SquadForge'un kendi tabloları (`teams`, `team_members`, `matches`
gibi) `squad_forge` şemasında olduğu için önlerine `squad_forge.` yazılır. Canlı veride `UPDATE` ya da `DELETE`
yapmadan önce mutlaka yedek al: `sudo squadforge-backup`.

```bash
sudo docker exec -it squadforge-redis-1 redis-cli
```
Redis komut satırını açar (parola otomatik girilir). İçeride:

| Komut | Ne yapar |
| --- | --- |
| `PING` | `PONG` dönerse Redis çalışıyordur |
| `DBSIZE` | kayıtlı anahtar sayısı |
| `INFO memory` | bellek kullanımı |
| `exit` | çıkar |

Redis'te `FLUSHALL`/`FLUSHDB` çalıştırma: oturum anahtarları da orada durur; açık sıfırlama ve doğrulama
bağlantıları geçersiz olur.

```bash
sudo docker exec squadforge-rabbitmq-1 rabbitmqctl list_queues name messages consumers
```
Olay kuyruğunu, bekleyen mesaj sayısını ve dinleyen sayısını gösterir. Normalde `SquadForge 0 1` görürsün;
`messages` sürekli artıyorsa API olayları işleyemiyor demektir (API loglarına bak).

```bash
sudo docker exec squadforge-rabbitmq-1 rabbitmqctl list_connections user state
```
RabbitMQ'ya bağlı uygulamaları gösterir; API `squadforge running` olarak görünmelidir.

### Grafik araçlarla, SSH tüneliyle

Bu servisler internete açık değildir; sunucunun yalnızca kendi içinden erişilebilir. SSH tüneli, kendi
bilgisayarında açtığın bir portu SSH bağlantısının içinden sunucudaki o adrese taşır. Böylece dışarıya hiçbir
port açmadan, bilgisayarındaki araçlarla bağlanırsın.

**1. Tüneli aç** (ayrı bir terminal penceresinde):

```bash
ssh -N -p 25416 -i ~/.ssh/squadforge_vulut_ed25519 -L 15432:127.0.0.1:5432 -L 16379:127.0.0.1:6379 -L 25672:127.0.0.1:15672 sfadmin@104.249.19.44
```
Bu bilgisayardaki 15432, 16379 ve 25672 portlarını sunucudaki PostgreSQL, Redis ve RabbitMQ paneline şifreli
olarak bağlar. Komut bir şey yazmadan bekler; bu normaldir. Pencere açık kaldığı sürece tünel çalışır,
`Ctrl+C` ile kapanır. Portlar, yerel geliştirmedeki Docker'la (5432, 6379, 15672) çakışmasın diye farklı seçildi.

**2. Parolaları al** ([Parolaları görmek](#parolaları-görmek)).

**3. Araçla bağlan:**

| Araç | Bağlantı ayarları |
| --- | --- |
| Rider: Database paneli → `+` → Data Source → PostgreSQL | Host `localhost`, Port `15432`, Database `squadforge`, User `squadforge`, Password `POSTGRES_PASSWORD` |
| DBeaver ya da pgAdmin | aynı bilgiler |
| Redis Insight: Add Redis database | Host `localhost`, Port `16379`, Username boş, Password `REDIS_PASSWORD` |
| RabbitMQ paneli | tarayıcıda `http://localhost:25672`, Username `squadforge`, Password `RABBITMQ_PASSWORD` |

RabbitMQ panelinde **Queues** sekmesi bekleyen mesajları, **Connections** sekmesi bağlı API'yi gösterir.
Canlı veritabanında elle değişiklik yapmadan önce `sudo squadforge-backup` ile yedek al.

### Parolaları görmek

```bash
ssh -p 25416 -i ~/.ssh/squadforge_vulut_ed25519 sfadmin@104.249.19.44 "sudo grep -E '^(POSTGRES|REDIS|RABBITMQ)_PASSWORD' /opt/squadforge/.env"
```
Veritabanı, Redis ve RabbitMQ parolalarını ekrana yazar. Bunları bir dosyaya, hele bir repo klasörüne kaydetme.

## 7. Yeni sürüm dağıtmak

Dağıtım kendi bilgisayarından, **backend repo klasöründe Git Bash ile** yapılır. Web arayüzü için Node.js kurulu
olmalı; `squadforge-ui` reposu backend reposunun yanında durmalı.

Önerilen akış: yerelde geliştir ve test et, commit at, sonra dağıt. Commit atmadan dağıtılan sürümün adının
sonuna `-dirty` eklenir.

```bash
bash deploy/deploy.sh
```
API'yi ve web arayüzünü sırayla dağıtır. Çoğu zaman yalnızca bu yeterli.

```bash
bash deploy/deploy.sh api
```
Yalnızca API'yi dağıtır. Sırasıyla:
1. Kodu sunucuya yükler, Docker imajını orada derler.
2. Veritabanının yedeğini alır.
3. Yeni sürümü başlatır; yeni migration'lar açılışta uygulanır.
4. Sağlık kontrolünü bekler. **Yeni sürüm sağlıklı açılmazsa otomatik olarak önceki sürüme döner** ve hatanın
   logunu gösterir.

```bash
bash deploy/deploy.sh web
```
Yalnızca web arayüzünü dağıtır. Arayüz bu bilgisayarda derlenir, sunucuya yüklenir ve tek adımda yayına alınır;
ziyaretçiler hiçbir an yarım bir site görmez. Son 5 sürüm sunucuda saklanır.

```bash
bash deploy/deploy.sh setup
```
`deploy/` klasöründeki sunucu dosyalarını (nginx ayarları, yardımcı script'ler, compose dosyası) sunucuya
kurar. nginx ayarını ya da `deploy/server/` altındaki bir script'i değiştirdiğinde çalıştır. Parolalara ve
sertifikalara dokunmaz.

```bash
dotnet ef migrations add DegisiklikAdi -p host/SquadForge.HttpApi.Host -s host/SquadForge.HttpApi.Host
```
Veritabanı şemasını değiştiren bir geliştirme yaptığında migration oluşturur. Dağıtımda otomatik uygulanır.
Migration'lar geri alınamaz; dağıtım bu yüzden öncesinde yedek alır.

## 8. Geri dönmek (rollback)

Önce sunucuya bağlan ve `cd /opt/squadforge` yap.

```bash
sudo docker image ls squadforge-api
```
Sunucuda duran API sürümlerini (son 3) listeler. `TAG` sütunu commit'in kısa adıdır.

```bash
sudo sed -i 's/^API_TAG=.*/API_TAG=ESKI_ETIKET/' .env && sudo docker compose up -d --wait api
```
API'yi listedeki eski bir sürüme döndürür (`ESKI_ETIKET` yerine o sürümün etiketini yaz). Yeni sürüm bir
migration getirdiyse eski sürüm yeni şemayla çalışmayabilir; o durumda veritabanını da yedekten dön.

```bash
ls -1t /var/www/squadforge/releases
```
Sunucudaki web arayüzü sürümlerini yeniden eskiye listeler.

```bash
sudo ln -sfn /var/www/squadforge/releases/ESKI_SURUM /var/www/squadforge/current
```
Web arayüzünü listedeki eski bir sürüme döndürür. Hemen geçerli olur, nginx'i yeniden başlatmak gerekmez.

## 9. Yedekler

Her gece 03:30'da veritabanı ve takım logoları otomatik yedeklenir; 7 günlük ve 4 haftalık kopya tutulur.
Yedekler sunucunun kendi diskindedir, bu yüzden arada bir bilgisayarına da indir.

```bash
sudo squadforge-backup
```
Hemen bir yedek alır (veritabanı ve logolar). Elle veri değiştirmeden önce çalıştır.

```bash
sudo ls -lh /opt/squadforge/backups/daily /opt/squadforge/backups/weekly
```
Yedekleri tarih ve boyutlarıyla listeler.

```bash
ssh -p 25416 -i ~/.ssh/squadforge_vulut_ed25519 sfadmin@104.249.19.44 "sudo cat /opt/squadforge/backups/daily/squadforge-TARIH.dump" > ~/squadforge-yedek-TARIH.dump
```
Bir veritabanı yedeğini bu bilgisayarın ana klasörüne indirir (`TARIH` yerine örneğin `2026-10-22`). Repo
klasörüne kaydetme; içinde kullanıcı bilgileri var.

Veritabanını bir yedekten geri yüklemek (mevcut veriyi yedektekiyle değiştirir):

```bash
cd /opt/squadforge && sudo docker compose stop api
```
Geri yükleme sırasında API'nin veritabanına yazmaması için API'yi durdurur.

```bash
sudo sh -c 'docker compose exec -T postgres pg_restore -U squadforge -d squadforge --clean --if-exists < backups/daily/squadforge-TARIH.dump'
```
Yedeği geri yükler. `--clean` önce mevcut tabloları siler, sonra yedektekileri kurar.

```bash
sudo docker compose start api
```
API'yi yeniden başlatır.

## 10. Bakım işleri

```bash
ssh -t -p 25416 -i ~/.ssh/squadforge_vulut_ed25519 sfadmin@104.249.19.44 "sudo squadforge-smtp"
```
E-posta (SMTP) ayarlarını sorarak değiştirir ve API'yi yeniden başlatır. Resend anahtarını yenilediğinde
kullanılır; anahtar yazılırken ekranda görünmez.

```bash
ssh -t -p 25416 -i ~/.ssh/squadforge_vulut_ed25519 sfadmin@104.249.19.44 "sudo squadforge-turnstile"
```
Kayıt, doğrulama maili ve "şifremi unuttum" formlarındaki robot doğrulamasının (Cloudflare Turnstile) anahtarlarını
sorar ve API'yi yeniden başlatır. Anahtarları Cloudflare panelinde **Turnstile → Add widget** ile
`squadforge.com.tr` için oluşturduğun widget'tan al (mod: Managed). Secret key yazılırken ekranda görünmez; iki
anahtar da boşsa doğrulama kapalıdır. Kayıt olup 7 gün içinde e-postasını doğrulamayan, hiç giriş yapmamış ve
hiçbir takıma girmemiş hesaplar API tarafından 6 saatte bir kendiliğinden silinir.

```bash
bash deploy/deploy.sh rotate-secrets
```
Veritabanı, Redis ve RabbitMQ parolalarını, şifreleme anahtarını ve giriş token'larını imzalayan sertifikayı
yeniler; veri kaybolmaz. Herkes bir kez yeniden giriş yapar. Bir parolanın sızdığından şüphelendiğinde ve
**Eylül 2028'de** (imzalama sertifikası 21 Ekim 2028'de dolar) çalıştır.

```bash
bash deploy/deploy.sh origin-cert DOSYA.pem
```
Cloudflare'den alınan Origin sertifikasını sunucuya kurar. Mevcut sertifika 2041'e kadar geçerli; normalde
gerekmez.

```bash
sudo squadforge-cloudflare-sync
```
Cloudflare'in IP listesini indirip güvenlik duvarını ve nginx'i günceller. Her pazartesi kendiliğinden çalışır.

```bash
sudo ufw status
```
Güvenlik duvarı kurallarını gösterir: SSH (25416) herkese, 80/443 yalnızca Cloudflare'e açıktır.

```bash
sudo fail2ban-client status sshd
```
SSH'ye kaba kuvvet denemesi yapıp engellenen IP'leri gösterir (10 dakikada 5 hatalı deneme = 1 saat engel).

```bash
sudo apt update && sudo apt upgrade
```
Sunucu paketlerini elle günceller. Güvenlik güncellemeleri zaten her gün kendiliğinden kurulur, gerekirse sunucu
gece 04:30'da yeniden başlar.

```bash
sudo docker image prune -f && sudo docker builder prune -f
```
Kullanılmayan Docker imajlarını ve derleme önbelleğini siler; disk dolmaya başladığında çalıştır. Verilere
dokunmaz.

## 11. Bir sorun olduğunda

**Site açılmıyor:**
1. `https://api.squadforge.com.tr/health` adresini aç. `Healthy` dönüyorsa sorun web tarafındadır.
2. `bash deploy/deploy.sh status` ile servislerin durumuna bak.
3. Bir servis `unhealthy` ya da `Exited` ise o servisin loglarına bak ([Loglar](#4-loglar)), sonra
   `cd /opt/squadforge && sudo docker compose up -d` ile ayağa kaldır.
4. Sorun yeni bir dağıtımdan sonra başladıysa önceki sürüme dön ([Geri dönmek](#8-geri-dönmek-rollback)).
5. Cloudflare 5xx hata sayfası gösteriyorsa (521, 522, 526): 521/522 sunucuya ya da nginx'e ulaşılamadığını,
   526 sertifika sorununu gösterir; `sudo systemctl status nginx` ve `sudo nginx -t` ile kontrol et.

**Sunucuya saldırı var (çok sayıda istek):** Cloudflare panelinde squadforge.com.tr için **Under Attack Mode**'u
aç (Overview sayfasındaki hızlı ayarlarda ya da Security bölümünde). Ziyaretçiler birkaç saniyelik bir kontrolden
geçer, saldırı Cloudflare'de durur. Sakinleşince kapat.

**Kayıt ya da şifre sıfırlama "robot doğrulaması" hatası veriyor:** `sudo docker logs --since 1h squadforge-api-1
2>&1 | grep -i turnstile` ile nedenine bak. "could not be reached" Cloudflare'e ulaşılamadığını, "refused" token'ın
reddedildiğini gösterir; anahtarlar yanlışsa `sudo squadforge-turnstile` ile yeniden gir.

**Tarayıcı konsolunda "Content Security Policy" hatası var:** Sitenin güvenlik başlığı yalnızca uygulamanın kendi
dosyalarına ve Cloudflare'in Turnstile, Web Analytics ve Bot Fight Mode betiklerine izin verir
(`deploy/server/nginx/squadforge-web-headers.conf`). Cloudflare panelinde sayfaya betik ekleyen başka bir özellik
açarsan (ör. Zaraz) onun adresini bu dosyaya ekleyip `bash deploy/deploy.sh setup` ile dağıt. Bot Fight Mode'un
sayfaya eklediği betik her yanıtta değişen bir anahtarla (nonce) çalışır; bu yüzden ana sayfa (`index.html`)
tarayıcıda saklanmaz.

**E-postalar gitmiyor:** `sudo docker logs --since 1h squadforge-api-1 2>&1 | grep -iE "smtp|mail"` ile hataya bak,
Resend panelinde Emails sayfasından gönderim kayıtlarını kontrol et. SMTP bilgilerini `sudo squadforge-smtp` ile
yeniden gir.

**SSH'ye giremiyorum:** Kendi IP'ni fail2ban engellemiş olabilir (1 saat sonra kalkar). Hemen girmen gerekiyorsa
Vulut panelindeki web konsolundan root olarak gir ve `fail2ban-client set sshd unbanip SENIN_IPN` çalıştır.
