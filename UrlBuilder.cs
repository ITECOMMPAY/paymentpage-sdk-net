namespace ECommPay.PaymentPage.SDK;

public class UrlBuilder: UriBuilder
{
    private readonly ISignatureHandler _handler;

    public UrlBuilder(ISignatureHandler handler)
    {
        _handler = handler;
    }
    
    public string GetUrl(IPayment payment)
    {
        if (payment.IsTestMode())
        {
            payment.Dictionary().Add("inner_service", "editor");
            payment.Dictionary().Add("editorAction", "list");
        }

        SanitizeParams(payment.Dictionary());

        var signature = _handler.Sign(payment);
        payment.Dictionary().Add("signature", signature);
        Query = payment.ToString();
        return ToString();
    }

    /// <summary>
    /// Remove signature delimiter from parameters keys and values.
    /// </summary>
    /// <param name="parameters">Payment parameters</param>
    private static void SanitizeParams(IDictionary<string, object> parameters)
    {
        const string delimiter = ISignatureHandler.ItemsDelimiter;

        foreach (var (key, value) in parameters.ToList())
        {
            var text = value?.ToString();
            var sanitizedValue = text != null && text.Contains(delimiter) ? text.Replace(delimiter, "") : value;
            var sanitizedKey = key.Replace(delimiter, "");

            if (sanitizedKey != key)
            {
                parameters.Remove(key);
            }

            parameters[sanitizedKey] = sanitizedValue!;
        }
    }
}