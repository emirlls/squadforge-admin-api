<!DOCTYPE html>
<html lang="{{ L "Email:Language" }}">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="color-scheme" content="light">
  <meta name="supported-color-schemes" content="light">
  <title>SquadForge</title>
</head>
<body style="margin:0;padding:0;background-color:#f4f6f8;-webkit-text-size-adjust:100%;">
  <!-- Mail clients ignore <style> blocks unevenly; everything is inline and laid out with tables. -->
  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#f4f6f8;">
    <tr>
      <td align="center" style="padding:32px 16px;">
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:560px;">
          <tr>
            <td style="background-color:#080b10;border-radius:16px 16px 0 0;padding:22px 32px;">
              <span style="font-family:'Barlow Condensed','Arial Narrow',Arial,sans-serif;font-size:24px;font-weight:800;letter-spacing:2px;color:#ffffff;">SQUAD</span><span style="font-family:'Barlow Condensed','Arial Narrow',Arial,sans-serif;font-size:24px;font-weight:800;letter-spacing:2px;color:#22c55e;">FORGE</span>
            </td>
          </tr>
          <tr>
            <td style="height:4px;line-height:4px;font-size:0;background-color:#16a34a;">&nbsp;</td>
          </tr>
          <tr>
            <td style="background-color:#ffffff;border-radius:0 0 16px 16px;padding:36px 32px 32px;font-family:Inter,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#0d1622;">
              {{ content }}
            </td>
          </tr>
          <tr>
            <td align="center" style="padding:24px 16px 0;font-family:Inter,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;font-size:12px;line-height:18px;color:#5d6b7e;">
              {{ L "Email:Footer" }}<br>
              <a href="https://squadforge.com.tr" style="color:#5d6b7e;text-decoration:underline;">squadforge.com.tr</a>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>
