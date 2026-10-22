<div style="display:none;max-height:0;overflow:hidden;opacity:0;color:#ffffff;">{{ L "Email:PasswordReset:Preheader" model.valid_hours }}</div>
<h1 style="margin:0 0 20px;font-family:'Barlow Condensed','Arial Narrow',Arial,sans-serif;font-size:30px;line-height:34px;font-weight:800;letter-spacing:0.5px;text-transform:uppercase;color:#0d1622;">{{ L "Email:PasswordReset:Title" }}</h1>
<p style="margin:0 0 12px;font-size:16px;line-height:24px;">{{ L "Email:Greeting" (model.user_name | html.escape) }}</p>
<p style="margin:0 0 28px;font-size:16px;line-height:24px;color:#33404f;">{{ L "Email:PasswordReset:Body" }}</p>
<table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:0 0 28px;">
  <tr>
    <td align="center" bgcolor="#16a34a" style="border-radius:10px;">
      <a href="{{ model.link | html.escape }}" target="_blank" style="display:inline-block;padding:14px 30px;font-family:Inter,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;font-size:16px;font-weight:700;color:#ffffff;text-decoration:none;border-radius:10px;">{{ L "Email:PasswordReset:Button" }}</a>
    </td>
  </tr>
</table>
<table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:0 0 24px;">
  <tr>
    <td style="background-color:#f0fdf4;border-left:4px solid #16a34a;border-radius:6px;padding:12px 16px;font-size:14px;line-height:21px;color:#33404f;">
      {{ L "Email:PasswordReset:Validity" model.valid_hours }}
    </td>
  </tr>
</table>
<p style="margin:0 0 24px;font-size:14px;line-height:21px;color:#5d6b7e;">{{ L "Email:PasswordReset:NotYou" }}</p>
<p style="margin:0;padding-top:20px;border-top:1px solid #e2e7ee;font-size:12px;line-height:18px;color:#5d6b7e;">
  {{ L "Email:LinkFallback" }}<br>
  <a href="{{ model.link | html.escape }}" style="color:#16a34a;word-break:break-all;">{{ model.link | html.escape }}</a>
</p>
