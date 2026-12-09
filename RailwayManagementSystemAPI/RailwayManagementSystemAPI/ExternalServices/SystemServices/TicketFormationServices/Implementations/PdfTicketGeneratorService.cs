using System.Globalization;
using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RailwayManagementSystemAPI.ExternalDTO.TicketBookingDTO.ClientDTO.UserTicketManagement;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.TicketFormationServices.Interfaces;
using RailwayManagementSystemAPI.ExternalServices.SystemServices.TranslationServices.Translators.Interfaces;

namespace RailwayManagementSystemAPI.ExternalServices.SystemServices.TicketFormationServices.Implementations
{
    public class PdfTicketGeneratorService : IPdfTicketGeneratorService
    {
        // Палітра сайту Shevchenko Railway
        private const string NavyColor = "#0b1f44";
        private const string BlueColor = "#0052cc";
        private const string LimeColor = "#d4e157";
        private const string TrainPillColor = "#2f54eb";
        private const string WordmarkBlueColor = "#1f5eff";
        private const string InkColor = "#13203a";
        private const string SoftBackgroundColor = "#f3f6fb";
        private const string BorderColor = "#dbe3ef";
        private const string MutedTextColor = "#5b6b86";
        private const string FaintTextColor = "#8a97ad";

        private static readonly CultureInfo UkrainianCulture = _GetUkrainianCulture();

        private readonly IQRCodeGeneratorService qr_code_generator_service;
        private readonly IStationTranslator station_translator;
        private readonly ICarriageTypeTranslator carriage_type_translator;
        private readonly ITrainRoutesTranslator train_routes_translator;
        private readonly ITicketStatusTranslator ticket_status_translator;
        public PdfTicketGeneratorService(IQRCodeGeneratorService qr_code_generator_service, IStationTranslator station_translator,
            ICarriageTypeTranslator carriage_type_translator, ITrainRoutesTranslator train_routes_translator, ITicketStatusTranslator ticket_status_translator)
        {
            this.qr_code_generator_service = qr_code_generator_service;
            this.station_translator = station_translator;
            this.carriage_type_translator = carriage_type_translator;
            this.train_routes_translator = train_routes_translator;
            this.ticket_status_translator = ticket_status_translator;
            Settings.License = LicenseType.Community;
        }
        public byte[] GenerateTicketPdf(ExternalProfileTicketBookingDto ticket_booking)
        {
            if (string.IsNullOrEmpty(ticket_booking.Qr_Code) && ticket_booking.Full_Ticket_Id is not null)
            {
                ticket_booking.Qr_Code = qr_code_generator_service.GenerateQrCodeBase64(ticket_booking.Full_Ticket_Id.ToString());
            }
            Document document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Verdana).FontColor(InkColor));

                    page.Content().Column(column =>
                    {
                        column.Spacing(14);
                        column.Item().Element(container => _ConstructHeader(container, ticket_booking));
                        column.Item().Element(container => _ConstructStatementBar(container, ticket_booking));
                        column.Item().Element(container => _ConstructTicketCard(container, ticket_booking));
                        column.Item().Element(_ConstructBoardingNotice);
                        column.Item().Element(_ConstructPassengerInformation);
                    });
                    page.Footer().Element(_ConstructFooter);
                });
            });
            return document.GeneratePdf();
        }
        public void TranslateTicketIntoUkrainian(ExternalProfileTicketBookingDto ticket_booking_profile_for_pdf)
        {
            ticket_booking_profile_for_pdf.Full_Route_Starting_Station_Title = station_translator.TranslateStationTitleIntoUkrainian(ticket_booking_profile_for_pdf.Full_Route_Starting_Station_Title)!;
            ticket_booking_profile_for_pdf.Full_Route_Ending_Station_Title = station_translator.TranslateStationTitleIntoUkrainian(ticket_booking_profile_for_pdf.Full_Route_Ending_Station_Title)!;
            ticket_booking_profile_for_pdf.Trip_Starting_Station_Title = station_translator.TranslateStationTitleIntoUkrainian(ticket_booking_profile_for_pdf.Trip_Starting_Station_Title)!;
            ticket_booking_profile_for_pdf.Trip_Ending_Station_Title = station_translator.TranslateStationTitleIntoUkrainian(ticket_booking_profile_for_pdf.Trip_Ending_Station_Title)!;
            ticket_booking_profile_for_pdf.Carriage_Type = carriage_type_translator.TranslateCarriageTypeIntoUkrainian(ticket_booking_profile_for_pdf.Carriage_Type)!;
            ticket_booking_profile_for_pdf.Train_Route_Id = train_routes_translator.TranslateTrainRouteIdIntoUkrainian(ticket_booking_profile_for_pdf.Train_Route_Id)!;
            ticket_booking_profile_for_pdf.Ticket_Status = ticket_status_translator.TranslateTicketStatusIntoUkrainian(ticket_booking_profile_for_pdf.Ticket_Status)!;
        }

        // ---------- Шапка: темно-синя смуга з логотипом і номером квитка ----------
        private void _ConstructHeader(IContainer container, ExternalProfileTicketBookingDto ticket_booking)
        {
            container.Column(column =>
            {
                // Текстовий логотип, як у шапці сайту (емблему додамо пізніше)
                column.Item().PaddingHorizontal(4).PaddingBottom(12).Row(row =>
                {
                    row.RelativeItem().AlignMiddle().Column(brand =>
                    {
                        brand.Item().Text(text =>
                        {
                            text.Span("Shevchenko ").FontSize(22).ExtraBold().FontColor(NavyColor);
                            text.Span("Railway").FontSize(22).ExtraBold().FontColor(WordmarkBlueColor);
                        });
                        brand.Item().PaddingTop(2).Text("ЕЛЕКТРОННИЙ ПОСАДКОВИЙ ДОКУМЕНТ  ·  BOARDING DOCUMENT")
                            .FontSize(7).SemiBold().LetterSpacing(0.04f).FontColor(MutedTextColor);
                    });

                    row.AutoItem().AlignMiddle().Background(NavyColor).CornerRadius(10).PaddingVertical(8).PaddingHorizontal(12).Column(ticket_number =>
                    {
                        ticket_number.Item().AlignRight().Text("№ КВИТКА  ·  TICKET NO.").FontSize(6.5f).SemiBold().LetterSpacing(0.05f).FontColor("#aab8d6");
                        ticket_number.Item().AlignRight().PaddingTop(2).Text(ticket_booking.Full_Ticket_Id?.ToString().ToUpper() ?? "—")
                            .FontSize(8).Bold().FontColor(Colors.White);
                        ticket_number.Item().AlignRight().PaddingTop(3).Text($"Сформовано {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(6.5f).FontColor("#aab8d6");
                    });
                });
                // «Рейка» під шапкою: темно-синя з синім відрізком
                column.Item().Height(3).Row(rail =>
                {
                    rail.RelativeItem(4).Background(NavyColor);
                    rail.RelativeItem(1).Background(WordmarkBlueColor);
                });
            });
        }

        // ---------- Рядок-підстава для проїзду + статус квитка ----------
        private void _ConstructStatementBar(IContainer container, ExternalProfileTicketBookingDto ticket_booking)
        {
            (string status_text_color, string status_background_color) = _GetStatusColors(ticket_booking.Ticket_Status);

            container.Background(SoftBackgroundColor).CornerRadius(10).PaddingVertical(9).PaddingHorizontal(14).Row(row =>
            {
                row.RelativeItem().AlignMiddle().Text(text =>
                {
                    text.Span("ЦЕЙ ПОСАДКОВИЙ ДОКУМЕНТ Є ПІДСТАВОЮ ДЛЯ ПРОЇЗДУ").FontSize(8.5f).ExtraBold().FontColor(NavyColor);
                    text.Span("   ·   valid travel document").FontSize(7.5f).Italic().FontColor(FaintTextColor);
                });

                row.AutoItem().AlignMiddle().Background(status_background_color).CornerRadius(20)
                    .PaddingVertical(3).PaddingHorizontal(10)
                    .Text((ticket_booking.Ticket_Status ?? "Активний").ToUpper())
                    .FontSize(7.5f).ExtraBold().LetterSpacing(0.05f).FontColor(status_text_color);
            });
        }

        // ---------- Основна картка квитка з корінцем для QR ----------
        private void _ConstructTicketCard(IContainer container, ExternalProfileTicketBookingDto ticket_booking)
        {
            container.Border(1).BorderColor(BorderColor).CornerRadius(14).Row(row =>
            {
                row.RelativeItem().Padding(18).Column(column =>
                {
                    column.Spacing(16);

                    column.Item().Column(passenger =>
                    {
                        passenger.Item().Element(c => _Label(c, "ПАСАЖИР  ·  PASSENGER"));
                        passenger.Item().PaddingTop(3)
                            .Text($"{ticket_booking.Passenger_Surname} {ticket_booking.Passenger_Name}".ToUpper())
                            .FontSize(18).ExtraBold().FontColor(NavyColor);
                    });

                    column.Item().Element(c => _ConstructRoute(c, ticket_booking));
                    column.Item().Element(c => _ConstructTripDetails(c, ticket_booking));
                });

                // Лінія відриву корінця
                row.ConstantItem(1).PaddingVertical(14).LineVertical(1).LineColor(BorderColor).LineDashPattern(new[] { 4f, 3f });

                row.ConstantItem(152).Padding(14).Element(c => _ConstructQrStub(c, ticket_booking));
            });
        }

        private void _ConstructRoute(IContainer container, ExternalProfileTicketBookingDto ticket_booking)
        {
            container.Row(row =>
            {
                row.RelativeItem().Element(c => _StationBlock(c, "ВІДПРАВЛЕННЯ",
                    ticket_booking.Trip_Starting_Station_Title, ticket_booking.Departure_Time_From_Trip_Starting_Station, false));

                row.ConstantItem(100).PaddingTop(16).Column(middle =>
                {
                    middle.Item().AlignCenter().Text("В ДОРОЗІ").FontSize(6.5f).SemiBold().LetterSpacing(0.06f).FontColor(FaintTextColor);
                    middle.Item().AlignCenter().PaddingTop(1).Text(_FormatTripDuration(ticket_booking.Trip_Duration))
                        .FontSize(10).ExtraBold().FontColor(NavyColor);
                    middle.Item().PaddingTop(5).PaddingHorizontal(6).Row(line =>
                    {
                        line.AutoItem().Text("●").FontSize(7).FontColor(BlueColor);
                        line.RelativeItem().PaddingTop(4.5f).PaddingHorizontal(2).LineHorizontal(1.5f).LineColor(BlueColor).LineDashPattern(new[] { 3f, 2.5f });
                        line.AutoItem().Text("●").FontSize(7).FontColor(LimeColor);
                    });
                });

                row.RelativeItem().Element(c => _StationBlock(c, "ПРИБУТТЯ",
                    ticket_booking.Trip_Ending_Station_Title, ticket_booking.Arrival_Time_To_Trip_Ending_Station, true));
            });
        }

        private void _StationBlock(IContainer container, string label, string station, DateTime? time, bool align_right)
        {
            container.Column(column =>
            {
                IContainer Aligned(IContainer item) => align_right ? item.AlignRight() : item.AlignLeft();

                Aligned(column.Item()).Element(c => _Label(c, label));
                Aligned(column.Item().PaddingTop(2)).Text(time?.ToString("HH:mm") ?? "--:--")
                    .FontSize(30).ExtraBold().FontColor(BlueColor);
                Aligned(column.Item()).Text(station ?? "—").FontSize(12.5f).ExtraBold().FontColor(NavyColor);
                Aligned(column.Item().PaddingTop(2)).Text(_FormatDate(time)).FontSize(8).SemiBold().FontColor(MutedTextColor);
            });
        }

        private void _ConstructTripDetails(IContainer container, ExternalProfileTicketBookingDto ticket_booking)
        {
            string quality_class = ticket_booking.Carriage_Quality_Class?.ToUpper() ?? "";

            // Сітка 3×2: поїзд / вагон / місце, тип / клас / вартість
            container.Column(grid =>
            {
                grid.Spacing(8);

                grid.Item().Row(row =>
                {
                    row.Spacing(8);

                    // Стрічка поїзда: номер + клас поїзда, як на сайті («21Ш | C»)
                    string train_class = ticket_booking.Train_Route_Quality_Class?.ToUpper() ?? "";
                    row.RelativeItem().Element(c => _InfoCell(c, "ПОЇЗД · TRAIN", value =>
                        value.AlignLeft().CornerRadius(5).Row(train_row =>
                        {
                            train_row.AutoItem().Background(TrainPillColor).PaddingVertical(1).PaddingHorizontal(7)
                                .Text(ticket_booking.Train_Route_Id ?? "—").FontSize(12).ExtraBold().FontColor(Colors.White);
                            if (!string.IsNullOrEmpty(train_class))
                            {
                                train_row.AutoItem().Background(_GetQualityClassColor(train_class)).PaddingVertical(1).PaddingHorizontal(6)
                                    .Text(train_class).FontSize(12).ExtraBold().FontColor(Colors.White);
                            }
                        })));

                    row.RelativeItem().Element(c => _InfoCell(c, "ВАГОН · CAR", value =>
                        value.Text(ticket_booking.Passenger_Carriage_Position_In_Squad?.ToString() ?? "—").FontSize(14).ExtraBold().FontColor(NavyColor)));

                    row.RelativeItem().Element(c => _InfoCell(c, "МІСЦЕ · SEAT", value =>
                        value.Text(ticket_booking.Place_In_Carriage.ToString()).FontSize(14).ExtraBold().FontColor(NavyColor)));
                });

                grid.Item().Row(row =>
                {
                    row.Spacing(8);

                    row.RelativeItem().Element(c => _InfoCell(c, "ТИП · TYPE", value =>
                        value.Text(ticket_booking.Carriage_Type ?? "—").FontSize(12).ExtraBold().FontColor(NavyColor)));

                    row.RelativeItem().Element(c => _InfoCell(c, "КЛАС ВАГОНА", value =>
                        value.Row(class_row =>
                        {
                            if (string.IsNullOrEmpty(quality_class))
                            {
                                class_row.RelativeItem().Text("—").FontSize(12).ExtraBold().FontColor(NavyColor);
                                return;
                            }
                            class_row.AutoItem().AlignMiddle()
                                .Background(_GetQualityClassColor(quality_class)).CornerRadius(4)
                                .PaddingVertical(1).PaddingHorizontal(5)
                                .Text(quality_class).FontSize(10).ExtraBold().FontColor(Colors.White);
                            class_row.RelativeItem().PaddingLeft(6).AlignMiddle()
                                .Text(_GetQualityClassTitle(quality_class)).FontSize(8.5f).Bold().FontColor(MutedTextColor);
                        })));

                    // Вартість: місце під ціну, поки порожнє (дані про ціну додамо пізніше)
                    row.RelativeItem().Element(c => _InfoCell(c, "ВАРТІСТЬ · FARE", value =>
                        value.BorderBottom(1).BorderColor(BorderColor).AlignRight()
                            .Text("₴").FontSize(12).ExtraBold().FontColor(FaintTextColor)));
                });
            });
        }

        private void _ConstructQrStub(IContainer container, ExternalProfileTicketBookingDto ticket_booking)
        {
            byte[] qr_bytes = _GetQrImageBytes(ticket_booking.Qr_Code);

            container.Column(column =>
            {
                column.Item().AlignCenter().Element(c => _Label(c, "QR ДЛЯ ПОСАДКИ"));

                IContainer qr_frame = column.Item().PaddingTop(8).AlignCenter().Width(122).Height(122)
                    .Border(1).BorderColor(BorderColor).CornerRadius(10).Padding(5);
                if (qr_bytes.Length > 0)
                {
                    qr_frame.Image(qr_bytes).FitArea();
                }
                else
                {
                    qr_frame.AlignCenter().AlignMiddle().Text("QR недоступний").FontSize(7).FontColor(FaintTextColor);
                }

                column.Item().PaddingTop(8).AlignCenter().Text(text =>
                {
                    text.AlignCenter();
                    text.Span("Покажіть провіднику разом з документом, що посвідчує особу").FontSize(6.5f).FontColor(MutedTextColor);
                });

                string short_ticket_id = ticket_booking.Full_Ticket_Id?.ToString("N")[..8].ToUpper() ?? "—";
                column.Item().PaddingTop(8).AlignCenter().Background(SoftBackgroundColor).CornerRadius(6)
                    .PaddingVertical(3).PaddingHorizontal(8)
                    .Text($"№ {short_ticket_id}").FontSize(8).ExtraBold().LetterSpacing(0.05f).FontColor(NavyColor);
            });
        }

        // ---------- Умови посадки українською та англійською ----------
        private void _ConstructBoardingNotice(IContainer container)
        {
            container.Border(1).BorderColor(BorderColor).CornerRadius(12).Padding(14).Row(row =>
            {
                row.Spacing(18);
                row.RelativeItem().Text(text =>
                {
                    text.Justify();
                    text.DefaultTextStyle(x => x.FontSize(7.5f).FontColor(MutedTextColor).LineHeight(1.35f));
                    text.Span("Цей посадковий документ є підставою для проїзду без звернення до каси. " +
                              "Посадка здійснюється за пред'явлення документа, що посвідчує особу пасажира. " +
                              "Повернути квиток можна до відправлення поїзда в особистому кабінеті Shevchenko Railway.");
                });
                row.RelativeItem().Text(text =>
                {
                    text.Justify();
                    text.DefaultTextStyle(x => x.FontSize(7.5f).FontColor(MutedTextColor).LineHeight(1.35f));
                    text.Span("This boarding document is a valid travel document and does not require ticket office validation. " +
                              "Boarding is permitted upon presentation of a valid identity document. " +
                              "The ticket can be returned before the train's departure in your Shevchenko Railway account.");
                });
            });
        }

        // ---------- Відомості для пасажира + умовні позначення ----------
        private void _ConstructPassengerInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Spacing(10);

                column.Item().Row(row =>
                {
                    row.Spacing(18);
                    row.RelativeItem().Column(ua =>
                    {
                        ua.Item().Element(c => _SectionTitle(c, "ВІДОМОСТІ ДЛЯ ПАСАЖИРА"));
                        ua.Item().PaddingTop(5).Element(c => _Bullet(c, "Перевіряйте дату, номер і час відправлення поїзда."));
                        ua.Item().PaddingTop(2).Element(c => _Bullet(c, "Поїздка починається зі станції, вказаної в посадковому документі."));
                        ua.Item().PaddingTop(2).Element(c => _Bullet(c, "Час відправлення та прибуття — київський."));
                    });
                    row.RelativeItem().Column(en =>
                    {
                        en.Item().Element(c => _SectionTitle(c, "INFORMATION FOR PASSENGERS"));
                        en.Item().PaddingTop(5).Element(c => _Bullet(c, "Check the date, number and departure time of the train."));
                        en.Item().PaddingTop(2).Element(c => _Bullet(c, "The trip begins at the station indicated in the boarding document."));
                        en.Item().PaddingTop(2).Element(c => _Bullet(c, "Departure and arrival times are given in Kyiv time."));
                    });
                });

                column.Item().Background(SoftBackgroundColor).CornerRadius(12).Padding(14).Row(row =>
                {
                    row.Spacing(18);
                    row.RelativeItem(1.3f).Column(types =>
                    {
                        types.Item().Element(c => _SectionTitle(c, "ТИПИ ВАГОНІВ  ·  CAR TYPES"));
                        types.Item().PaddingTop(6).Element(c => _LegendLine(c, "СВ", "2-місне купе (2 нижні полиці)"));
                        types.Item().PaddingTop(3).Element(c => _LegendLine(c, "Купе", "4-місне купе (2 нижні + 2 верхні полиці)"));
                        types.Item().PaddingTop(3).Element(c => _LegendLine(c, "Плацкарт", "спальний вагон відкритого типу без купе"));
                    });
                    row.RelativeItem().Column(classes =>
                    {
                        classes.Item().Element(c => _SectionTitle(c, "КЛАСИ  ·  CLASSES"));
                        classes.Item().PaddingTop(6).Element(c => _ClassLegendLine(c, "S", "преміум · premium"));
                        classes.Item().PaddingTop(3).Element(c => _ClassLegendLine(c, "A", "VIP-клас · VIP class"));
                        classes.Item().PaddingTop(3).Element(c => _ClassLegendLine(c, "B", "підвищений комфорт · comfort plus"));
                        classes.Item().PaddingTop(3).Element(c => _ClassLegendLine(c, "C", "стандарт · standard"));
                    });
                });
            });
        }

        // ---------- Підвал ----------
        private void _ConstructFooter(IContainer container)
        {
            container.BorderTop(1).BorderColor(BorderColor).PaddingTop(10).Row(row =>
            {
                row.RelativeItem().AlignMiddle().Column(column =>
                {
                    column.Item().Text("Зберігайте квиток до кінця поїздки. Друкуйте його лише за потреби — квиток можна показати зі смартфона.")
                        .FontSize(6.5f).FontColor(FaintTextColor);
                    column.Item().Text("Keep the ticket until the end of the trip. You can show it on your smartphone.")
                        .FontSize(6.5f).Italic().FontColor(FaintTextColor);
                });
                row.AutoItem().AlignMiddle().PaddingLeft(12).Background(NavyColor).CornerRadius(20).PaddingVertical(4).PaddingHorizontal(12).Text(text =>
                {
                    text.Span("Приємної подорожі! ").FontSize(8).ExtraBold().FontColor(Colors.White);
                    text.Span("Have a nice trip").FontSize(7.5f).SemiBold().FontColor(LimeColor);
                });
            });
        }

        // ---------- Дрібні будівельні блоки ----------
        private static void _Label(IContainer container, string text)
        {
            container.Text(text).FontSize(6.5f).Bold().LetterSpacing(0.06f).FontColor(FaintTextColor);
        }

        private static void _SectionTitle(IContainer container, string text)
        {
            container.Text(text).FontSize(7.5f).ExtraBold().LetterSpacing(0.05f).FontColor(NavyColor);
        }

        private static void _Bullet(IContainer container, string text)
        {
            container.Row(row =>
            {
                row.ConstantItem(10).Text("•").FontSize(8).Bold().FontColor(BlueColor);
                row.RelativeItem().Text(text).FontSize(7.5f).FontColor(MutedTextColor);
            });
        }

        private static void _LegendLine(IContainer container, string term, string description)
        {
            container.Text(text =>
            {
                text.Span(term).FontSize(7.5f).ExtraBold().FontColor(NavyColor);
                text.Span($" — {description}").FontSize(7.5f).FontColor(MutedTextColor);
            });
        }

        private static void _ClassLegendLine(IContainer container, string quality_class, string description)
        {
            container.Row(row =>
            {
                row.AutoItem().AlignMiddle().Width(14).Background(_GetQualityClassColor(quality_class)).CornerRadius(3)
                    .AlignCenter().Text(quality_class).FontSize(7).ExtraBold().FontColor(Colors.White);
                row.RelativeItem().AlignMiddle().PaddingLeft(6).Text(description).FontSize(7.5f).FontColor(MutedTextColor);
            });
        }

        private static void _InfoCell(IContainer container, string label, Action<IContainer> value)
        {
            container.Background(SoftBackgroundColor).CornerRadius(9).PaddingVertical(8).PaddingHorizontal(10).Column(column =>
            {
                column.Item().Element(c => _Label(c, label));
                column.Item().PaddingTop(4).Element(value);
            });
        }

        // Оригінальні кольори класів із сайту
        private static string _GetQualityClassColor(string quality_class)
        {
            return quality_class switch
            {
                "S" => "#ba55d3",
                "A" => "#ff4d4f",
                "B" => "#52c41a",
                "C" => "#1890ff",
                _ => "#8c8c8c"
            };
        }

        private static string _GetQualityClassTitle(string quality_class)
        {
            return quality_class switch
            {
                "S" => "преміум",
                "A" => "VIP-клас",
                "B" => "підвищений комфорт",
                "C" => "стандарт",
                _ => ""
            };
        }

        private static (string text_color, string background_color) _GetStatusColors(string? ticket_status)
        {
            return ticket_status switch
            {
                "Активний" => ("#389e0d", "#f0f9e8"),
                "Активований" => (BlueColor, "#e8f0ff"),
                "Тимчасово зарезервований" => ("#d46b08", "#fff4e6"),
                "Повернений" => ("#cf1322", "#fff1f0"),
                "Архівний" => (MutedTextColor, "#eef1f6"),
                _ => ("#389e0d", "#f0f9e8")
            };
        }

        private static string _FormatDate(DateTime? time)
        {
            if (time is null)
            {
                return "--.--.----";
            }
            string date = time.Value.ToString("d MMMM yyyy", UkrainianCulture);
            string day_of_week = time.Value.ToString("ddd", UkrainianCulture);
            return $"{date}, {day_of_week}";
        }

        private static string _FormatTripDuration(TimeSpan? duration)
        {
            if (duration is null)
            {
                return "—";
            }
            TimeSpan value = duration.Value;
            if (value.TotalDays >= 1)
            {
                return $"{(int)value.TotalDays} д {value.Hours} год {value.Minutes:00} хв";
            }
            return $"{value.Hours} год {value.Minutes:00} хв";
        }

        private static CultureInfo _GetUkrainianCulture()
        {
            try
            {
                return CultureInfo.GetCultureInfo("uk-UA");
            }
            catch (CultureNotFoundException)
            {
                return CultureInfo.InvariantCulture;
            }
        }

        public byte[] _GetQrImageBytes(string? base64String)
        {
            if (string.IsNullOrEmpty(base64String)) return Array.Empty<byte>();

            try
            {
                var parts = base64String.Split(',');
                var cleanBase64 = parts.Length > 1 ? parts[1] : parts[0];
                return Convert.FromBase64String(cleanBase64);
            }
            catch
            {
                return Array.Empty<byte>();
            }
        }

    }
}
