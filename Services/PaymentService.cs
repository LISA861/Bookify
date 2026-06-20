namespace Bookify.Services
{
    // =====================================================
    // PAYMENT RESULT — returned by all providers
    // =====================================================
    public class PaymentResult
    {
        public bool Success { get; set; }
        public string? Reference { get; set; }
        public string? AuthorizationUrl { get; set; }
        public string? Message { get; set; }
        public decimal Amount { get; set; }
    }

    // =====================================================
    // PAYMENT SERVICE
    // Swap provider by changing IPaymentProvider in DI
    // =====================================================
    public class PaymentService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<PaymentService> _logger;
        private readonly HttpClient _httpClient;

        public PaymentService(
            IConfiguration config,
            ILogger<PaymentService> logger,
            HttpClient httpClient)
        {
            _config = config;
            _logger = logger;
            _httpClient = httpClient;
        }

        // =====================================================
        // MOCK PAYMENT (current default)
        // =====================================================
        public Task<PaymentResult> InitializeMockPaymentAsync(
            string email,
            decimal amount,
            string reference)
        {
            _logger.LogInformation(
                "[PaymentService] Mock payment initialized | Ref: {Ref} | Amount: {Amount}",
                reference, amount);

            return Task.FromResult(new PaymentResult
            {
                Success = true,
                Reference = reference,
                AuthorizationUrl = null,
                Message = "Mock payment initialized successfully.",
                Amount = amount
            });
        }

        public Task<PaymentResult> VerifyMockPaymentAsync(string reference)
        {
            _logger.LogInformation(
                "[PaymentService] Mock payment verified | Ref: {Ref}", reference);

            return Task.FromResult(new PaymentResult
            {
                Success = true,
                Reference = reference,
                Message = "Mock payment verified successfully."
            });
        }

        // =====================================================
        // PAYSTACK
        // Uncomment and configure when ready
        // =====================================================

        /*
        public async Task<PaymentResult> InitializePaystackAsync(
            string email,
            decimal amount,
            string reference)
        {
            string secretKey = _config["Paystack:SecretKey"]!;

            var payload = new
            {
                email,
                amount    = (int)(amount * 100), // Paystack uses kobo
                reference,
                currency  = "NGN",
                callback_url = _config["Paystack:CallbackUrl"]
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", secretKey);

            var response = await _httpClient.PostAsJsonAsync(
                "https://api.paystack.co/transaction/initialize",
                payload);

            if (!response.IsSuccessStatusCode)
                return new PaymentResult { Success = false, Message = "Paystack init failed." };

            var result = await response.Content
                .ReadFromJsonAsync<PaystackInitResponse>();

            return new PaymentResult
            {
                Success          = true,
                Reference        = reference,
                AuthorizationUrl = result?.Data?.AuthorizationUrl,
                Amount           = amount
            };
        }

        public async Task<PaymentResult> VerifyPaystackAsync(string reference)
        {
            string secretKey = _config["Paystack:SecretKey"]!;

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", secretKey);

            var response = await _httpClient.GetAsync(
                $"https://api.paystack.co/transaction/verify/{reference}");

            if (!response.IsSuccessStatusCode)
                return new PaymentResult { Success = false, Message = "Verification failed." };

            var result = await response.Content
                .ReadFromJsonAsync<PaystackVerifyResponse>();

            bool success = result?.Data?.Status == "success";

            return new PaymentResult
            {
                Success   = success,
                Reference = reference,
                Amount    = (result?.Data?.Amount ?? 0) / 100m,
                Message   = result?.Data?.Status
            };
        }
        */

        // =====================================================
        // STRIPE
        // Uncomment and configure when ready
        // =====================================================

        /*
        public async Task<PaymentResult> InitializeStripeAsync(
            string email,
            decimal amount,
            string reference)
        {
            // Install: Stripe.net NuGet package
            // StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];

            // var options = new SessionCreateOptions
            // {
            //     PaymentMethodTypes = new List<string> { "card" },
            //     LineItems = new List<SessionLineItemOptions>
            //     {
            //         new SessionLineItemOptions
            //         {
            //             PriceData = new SessionLineItemPriceDataOptions
            //             {
            //                 Currency    = "usd",
            //                 UnitAmount  = (long)(amount * 100),
            //                 ProductData = new SessionLineItemPriceDataProductDataOptions
            //                 {
            //                     Name = "Bookify Appointment"
            //                 }
            //             },
            //             Quantity = 1
            //         }
            //     },
            //     Mode       = "payment",
            //     SuccessUrl = _config["Stripe:SuccessUrl"],
            //     CancelUrl  = _config["Stripe:CancelUrl"]
            // };

            // var service = new SessionService();
            // var session = await service.CreateAsync(options);

            // return new PaymentResult
            // {
            //     Success          = true,
            //     Reference        = session.Id,
            //     AuthorizationUrl = session.Url,
            //     Amount           = amount
            // };

            return new PaymentResult { Success = false, Message = "Stripe not configured." };
        }
        */

        // =====================================================
        // GENERATE REFERENCE
        // =====================================================
        public string GenerateReference()
        {
            return "BKF-" + Guid.NewGuid().ToString("N").ToUpper()[..12];
        }
    }
}