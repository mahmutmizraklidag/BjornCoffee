using BjornCoffee.Entities;

using System.Text;

namespace BjornCoffee.WEB.Tools
{
    public static class MailTemplates
    {
        public static string FranchiseTemplate(Franchise franchise)
        {
            var sb = new StringBuilder();

            sb.Append($@"
    <div style='font-family: Arial, sans-serif; max-width:650px; margin:auto; background:#fafafa; border:1px solid #eee; border-radius:10px; overflow:hidden;'>
        <!-- Header -->
        <div style='background:#018036; color:#fff; padding:25px; text-align:center;'>
            <h2 style='margin:0; font-size:22px;'>Bjorn Coffee Franchise Başvurusu</h2>
            <p style='margin-top:10px; font-size:14px;'>Sayın {franchise.Name}, başvurunuz başarıyla alınmıştır.</p>
        </div>

        <!-- İçerik -->
        <div style='padding:25px;'>
            <h3 style='color:#111; border-bottom:2px solid #f1f1f1; padding-bottom:8px;'>📋 Başvuru Bilgileri</h3>
            <table style='width:100%; border-collapse:collapse; margin-top:15px; font-size:15px;'>
                <tbody>
                    <tr>
                        <td style='padding:8px; font-weight:bold; width:40%;'>Ad Soyad:</td>
                        <td style='padding:8px;'>{franchise.Name}</td>
                    </tr>
                    <tr style='background:#f9f9f9;'>
                        <td style='padding:8px; font-weight:bold;'>Yaş:</td>
                        <td style='padding:8px;'>{franchise.Age}</td>
                    </tr>
                    <tr>
                        <td style='padding:8px; font-weight:bold;'>Telefon:</td>
                        <td style='padding:8px;'>{franchise.Phone}</td>
                    </tr>
                    <tr style='background:#f9f9f9;'>
                        <td style='padding:8px; font-weight:bold;'>E-posta:</td>
                        <td style='padding:8px;'>{franchise.Email}</td>
                    </tr>
                    <tr>
                        <td style='padding:8px; font-weight:bold;'>Adres:</td>
                        <td style='padding:8px;'>{franchise.Address}</td>
                    </tr>
                    <tr style='background:#f9f9f9;'>
                        <td style='padding:8px; font-weight:bold;'>Şehir:</td>
                        <td style='padding:8px;'>{franchise.City}</td>
                    </tr>
                    {(string.IsNullOrEmpty(franchise.Income) ? "" : $@"
                    <tr>
                        <td style='padding:8px; font-weight:bold;'>Mevcut Gelir Kaynağı:</td>
                        <td style='padding:8px;'>{franchise.Income}</td>
                    </tr>")}
                    {(string.IsNullOrEmpty(franchise.InvestmentAmount) ? "" : $@"
                    <tr style='background:#f9f9f9;'>
                        <td style='padding:8px; font-weight:bold;'>Yatırım Tutarı:</td>
                        <td style='padding:8px;'>{franchise.InvestmentAmount}</td>
                    </tr>")}
                    {(string.IsNullOrEmpty(franchise.FundingSource) ? "" : $@"
                    <tr>
                        <td style='padding:8px; font-weight:bold;'>Finansman Kaynağı:</td>
                        <td style='padding:8px;'>{franchise.FundingSource}</td>
                    </tr>")}
                    {(string.IsNullOrEmpty(franchise.Interest) ? "" : $@"
                    <tr style='background:#f9f9f9;'>
                        <td style='padding:8px; font-weight:bold;'>Franchise İlgisi:</td>
                        <td style='padding:8px;'>{franchise.Interest}</td>
                    </tr>")}
                    {(string.IsNullOrEmpty(franchise.Notes) ? "" : $@"
                    <tr>
                        <td style='padding:8px; font-weight:bold;'>Ek Notlar:</td>
                        <td style='padding:8px;'>{franchise.Notes}</td>
                    </tr>")}
                </tbody>
            </table>
        </div>

        <!-- Footer -->
        <div style='background:#018036; color:#fff; padding:15px; text-align:center; font-size:14px;'>
            <p style='margin:5px 0;'>Başvurunuz başarıyla tarafımıza iletilmiştir.</p>
            <p style='margin:0;'>© {DateTime.Now.Year} Bjorn Coffee | bjorncoffee.com</p>
        </div>
    </div>");

            return sb.ToString();
        }
        public static string FranchiseAdminTemplate(Franchise franchise)
        {
            var sb = new StringBuilder();

            sb.Append($@"
<div style='font-family: Arial, sans-serif; max-width:650px; margin:auto; background:#fafafa; border:1px solid #eee; border-radius:10px; overflow:hidden;'>

    <!-- Header -->
    <div style='background:#018036; color:#fff; padding:25px; text-align:center;'>
        <h2 style='margin:0; font-size:22px;'>Yeni Franchise Başvurusu</h2>
        <p style='margin-top:10px; font-size:14px;'>Sisteme yeni bir başvuru ulaştı.</p>
    </div>

    <!-- İçerik -->
    <div style='padding:25px;'>
        <h3 style='color:#111; border-bottom:2px solid #f1f1f1; padding-bottom:8px;'>📋 Başvuru Detayları</h3>
        <table style='width:100%; border-collapse:collapse; margin-top:15px; font-size:15px;'>
            <tbody>
                <tr>
                    <td style='padding:8px; font-weight:bold; width:40%;'>Ad Soyad:</td>
                    <td style='padding:8px;'>{franchise.Name}</td>
                </tr>
                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>Yaş:</td>
                    <td style='padding:8px;'>{franchise.Age}</td>
                </tr>
                <tr>
                    <td style='padding:8px; font-weight:bold;'>Telefon:</td>
                    <td style='padding:8px;'>{franchise.Phone}</td>
                </tr>
                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>E-posta:</td>
                    <td style='padding:8px;'>{franchise.Email}</td>
                </tr>
                <tr>
                    <td style='padding:8px; font-weight:bold;'>Adres:</td>
                    <td style='padding:8px;'>{franchise.Address}</td>
                </tr>
                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>Şehir:</td>
                    <td style='padding:8px;'>{franchise.City}</td>
                </tr>
                {(string.IsNullOrEmpty(franchise.Income) ? "" : $@"
                <tr>
                    <td style='padding:8px; font-weight:bold;'>Mevcut Gelir Kaynağı:</td>
                    <td style='padding:8px;'>{franchise.Income}</td>
                </tr>")}
                {(string.IsNullOrEmpty(franchise.InvestmentAmount) ? "" : $@"
                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>Yatırım Tutarı:</td>
                    <td style='padding:8px;'>{franchise.InvestmentAmount}</td>
                </tr>")}
                {(string.IsNullOrEmpty(franchise.FundingSource) ? "" : $@"
                <tr>
                    <td style='padding:8px; font-weight:bold;'>Finansman Kaynağı:</td>
                    <td style='padding:8px;'>{franchise.FundingSource}</td>
                </tr>")}
                {(string.IsNullOrEmpty(franchise.Interest) ? "" : $@"
                <tr style='background:#f9f9f9;'>
                    <td style='padding:8px; font-weight:bold;'>Franchise İlgisi:</td>
                    <td style='padding:8px;'>{franchise.Interest}</td>
                </tr>")}
                {(string.IsNullOrEmpty(franchise.Notes) ? "" : $@"
                <tr>
                    <td style='padding:8px; font-weight:bold;'>Ek Notlar:</td>
                    <td style='padding:8px;'>{franchise.Notes}</td>
                </tr>")}
            </tbody>
        </table>
    </div>

    <!-- Footer -->
    <div style='background:#018036; color:#fff; padding:15px; text-align:center; font-size:14px;'>
        <p style='margin:5px 0;'>Bu e-posta otomatik oluşturulmuştur.</p>
        <p style='margin:0;'>© {DateTime.Now.Year} Bjorn Coffee | Yönetim Bildirimi</p>
    </div>
</div>");

            return sb.ToString();
        }



    }
}
