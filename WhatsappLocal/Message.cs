namespace WhatsAppLocal
{
    public class Message
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public string Time { get; set; }
        public string Type { get; set; } = "user";

        public string Serialize() => $"{Sender}|{Text}|{Time}";

        public static Message Deserialize(string raw)
        {
            var parts = raw.Split('|');
            if (parts.Length < 3) return null;
            return new Message { Sender = parts[0], Text = parts[1], Time = parts[2] };
        }
    }
}