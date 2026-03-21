namespace WhatsAppLocal
{
    public class Message
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public string Time { get; set; }
        public string Type { get; set; } = "user";
        public string Id { get; set; } = "";

        public string Serialize() => $"{Type}|{Sender}|{Text}|{Time}|{Id}";

        public static Message Deserialize(string raw)
        {
            var parts = raw.Split('|');
            if (parts.Length < 4) 
            {
                // Fallback for older format if it ever happens in same session
                if (parts.Length == 3)
                    return new Message { Type = "user", Sender = parts[0], Text = parts[1], Time = parts[2], Id = "" };
                return null;
            }
            if (parts.Length == 4)
            {
                 return new Message { Type = parts[0], Sender = parts[1], Text = parts[2], Time = parts[3], Id = "" };
            }
            return new Message { Type = parts[0], Sender = parts[1], Text = parts[2], Time = parts[3], Id = parts[4] };
        }
    }
}