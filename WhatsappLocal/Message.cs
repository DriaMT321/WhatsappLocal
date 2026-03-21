namespace WhatsAppLocal
{
    public class Message
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public string Time { get; set; }
        public string Type { get; set; } = "user";
        public string Id { get; set; } = "";
        public string SenderId { get; set; } = "";

        public string Serialize() => $"{Type}|{Sender}|{Text}|{Time}|{Id}|{SenderId}";

        public static Message Deserialize(string raw)
        {
            var parts = raw.Split('|');
            if (parts.Length < 4) 
            {
                if (parts.Length == 3)
                    return new Message { Type = "user", Sender = parts[0], Text = parts[1], Time = parts[2], Id = "", SenderId = "" };
                return null;
            }
            if (parts.Length == 4)
            {
                 return new Message { Type = parts[0], Sender = parts[1], Text = parts[2], Time = parts[3], Id = "", SenderId = "" };
            }
            if (parts.Length == 5)
            {
                 return new Message { Type = parts[0], Sender = parts[1], Text = parts[2], Time = parts[3], Id = parts[4], SenderId = "" };
            }
            return new Message { Type = parts[0], Sender = parts[1], Text = parts[2], Time = parts[3], Id = parts[4], SenderId = parts[5] };
        }
    }
}