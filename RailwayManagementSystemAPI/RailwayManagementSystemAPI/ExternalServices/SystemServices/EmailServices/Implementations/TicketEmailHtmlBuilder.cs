using System.Globalization;
using System.Net;
using RailwayManagementSystemAPI.ExternalDTO.TicketBookingDTO.ClientDTO.UserTicketManagement;

namespace RailwayManagementSystemAPI.ExternalServices.SystemServices.EmailServices.Implementations
{
    /// <summary>
    /// Шматки HTML для листів із квитками (лише оформлення).
    /// Листи верстаються таблицями та inline-стилями, бо поштові клієнти не підтримують сучасний CSS.
    /// </summary>
    public static class TicketEmailHtmlBuilder
    {
        private static readonly CultureInfo UkrainianCulture = new CultureInfo("uk-UA");

        // Ті самі кольори класів, що й на мітках сайту та в PDF-квитку
        public static string GetQualityClassColor(string? quality_class)
        {
            return quality_class?.ToUpper() switch
            {
                "S" => "#ba55d3",
                "A" => "#ff4d4f",
                "B" => "#52c41a",
                "C" => "#1890ff",
                _ => "#8c8c8c"
            };
        }

        /// <summary>
        /// Підставляє в шаблон блоки оформлення поїздки: стрічку поїзда з класом,
        /// окремо час і дату відправлення/прибуття та час у дорозі.
        /// </summary>
        public static string ApplyTripDesignPlaceholders(string html, ExternalProfileTicketBookingDto ticket_booking_profile)
        {
            DateTime? departure = ticket_booking_profile.Departure_Time_From_Trip_Starting_Station;
            DateTime? arrival = ticket_booking_profile.Arrival_Time_To_Trip_Ending_Station;

            return html
                .Replace("{{Train_Badge}}", BuildTrainBadge(ticket_booking_profile.Train_Route_Id, ticket_booking_profile.Train_Route_Quality_Class))
                .Replace("{{Departure_Clock}}", departure?.ToString("HH:mm") ?? "--:--")
                .Replace("{{Departure_Date}}", _FormatDate(departure))
                .Replace("{{Arrival_Clock}}", arrival?.ToString("HH:mm") ?? "--:--")
                .Replace("{{Arrival_Date}}", _FormatDate(arrival))
                .Replace("{{Trip_Duration}}", _FormatDuration(departure, arrival));
        }

        /// <summary>
        /// Стрічка поїзда «21Ш | C», як на сайті
        /// </summary>
        public static string BuildTrainBadge(string? train_route_id, string? train_quality_class)
        {
            string number_cell = $@"<td style=""background:#2f54eb;color:#ffffff;font-size:13px;font-weight:800;padding:5px 9px;font-family:Inter,'Segoe UI',Arial,sans-serif;"">{WebUtility.HtmlEncode(train_route_id ?? "—")}</td>";
            string class_cell = string.IsNullOrEmpty(train_quality_class)
                ? ""
                : $@"<td style=""background:{GetQualityClassColor(train_quality_class)};color:#ffffff;font-size:13px;font-weight:800;padding:5px 8px;font-family:Inter,'Segoe UI',Arial,sans-serif;"">{WebUtility.HtmlEncode(train_quality_class.ToUpper())}</td>";
            return $@"<table role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""border-collapse:separate;border-radius:6px;overflow:hidden;display:inline-table;""><tr>{number_cell}{class_cell}</tr></table>";
        }

        /// <summary>
        /// Рядок пасажира: ім'я ліворуч, плашки «Вагон · тип [клас]» і «Місце» праворуч
        /// </summary>
        public static string BuildPassengerRow(ExternalProfileTicketBookingDto ticket_booking_profile, int? carriage_position_in_squad)
        {
            string passenger_full_name = WebUtility.HtmlEncode($"{ticket_booking_profile.Passenger_Surname} {ticket_booking_profile.Passenger_Name}");
            string carriage_type = WebUtility.HtmlEncode(ticket_booking_profile.Carriage_Type ?? "");
            string quality_class = ticket_booking_profile.Carriage_Quality_Class?.ToUpper() ?? "";
            string class_badge = string.IsNullOrEmpty(quality_class)
                ? ""
                : $@"&nbsp;<span style=""display:inline-block;min-width:14px;padding:0 4px;border-radius:4px;background:{GetQualityClassColor(quality_class)};color:#ffffff;font-size:11px;font-weight:800;line-height:16px;text-align:center;"">{WebUtility.HtmlEncode(quality_class)}</span>";
            const string chip_style = "display:inline-block;margin:2px 0 2px 6px;padding:4px 10px;border-radius:8px;background:#f2f5fa;color:#5b6b86;font-size:13px;font-weight:600;white-space:nowrap;";

            return $@"
                <tr>
                    <td class=""sr-stack"" style=""padding:12px 0;border-top:1px solid #e3e9f3;font-family:Inter,'Segoe UI',Arial,sans-serif;"">
                        <div style=""font-size:15px;font-weight:800;color:#0b1f44;"">{passenger_full_name}</div>
                    </td>
                    <td class=""sr-stack sr-stack-right"" align=""right"" style=""padding:12px 0;border-top:1px solid #e3e9f3;font-family:Inter,'Segoe UI',Arial,sans-serif;"">
                        <span style=""{chip_style}"">Вагон <b style=""color:#0b1f44;"">{carriage_position_in_squad?.ToString() ?? "—"}</b> &nbsp;·&nbsp; {carriage_type}{class_badge}</span>
                        <span style=""{chip_style}"">Місце <b style=""color:#0b1f44;"">{ticket_booking_profile.Place_In_Carriage}</b></span>
                    </td>
                </tr>";
        }

        private static string _FormatDate(DateTime? time)
        {
            if (time is null)
            {
                return "";
            }
            return time.Value.ToString("d MMMM, dddd", UkrainianCulture);
        }

        private static string _FormatDuration(DateTime? departure, DateTime? arrival)
        {
            if (departure is null || arrival is null || arrival <= departure)
            {
                return "";
            }
            TimeSpan duration = arrival.Value - departure.Value;
            int hours = (int)duration.TotalHours;
            return hours > 0 ? $"{hours} год {duration.Minutes:00} хв" : $"{duration.Minutes} хв";
        }
    }
}
