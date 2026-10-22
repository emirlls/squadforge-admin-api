<h1 style="margin:0 0 20px;font-family:'Barlow Condensed','Arial Narrow',Arial,sans-serif;font-size:30px;line-height:34px;font-weight:800;letter-spacing:0.5px;text-transform:uppercase;color:#0d1622;">{{ L "Email:EmailConfirmation:Title" }}</h1>
<p style="margin:0 0 28px;font-size:16px;line-height:24px;color:#33404f;">{{ L "Email:EmailConfirmation:Body" }}</p>
<table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:0 0 28px;">
  <tr>
    <td align="center" bgcolor="#16a34a" style="border-radius:10px;">
      <a href="{{ model.link | html.escape }}" target="_blank" style="display:inline-block;padding:14px 30px;font-family:Inter,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;font-size:16px;font-weight:700;color:#ffffff;text-decoration:none;border-radius:10px;">{{ L "Email:EmailConfirmation:Button" }}</a>
    </td>
  </tr>
</table>
<table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:0 0 24px;">
  <tr>
    <td style="background-color:#f0fdf4;border-left:4px solid #16a34a;border-radius:6px;padding:12px 16px;font-size:14px;line-height:21px;color:#33404f;">
      {{ L "Email:EmailConfirmation:Validity" model.valid_hours }}
    </td>
  </tr>
</table>
<p style="margin:0;font-size:14px;line-height:21px;color:#5d6b7e;">{{ L "Email:EmailConfirmation:NotYou" }}</p>
