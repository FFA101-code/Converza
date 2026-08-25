using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.ChatHubViewModels
{
    public class WhatsAppBusinessAccount
    {
        public string Object { get; set; }
        public List<WhatsAppEntry> Entry { get; set; }
    }

    public class WhatsAppEntry
    {
        public string Id { get; set; }
        public List<Changes> Changes { get; set; }
    }

    public class Changes
    {
        public Value Value { get; set; }
        public string Field { get; set; }
    }

    public class Value
    {
        public string MessagingProduct { get; set; }
        public Metadata Metadata { get; set; }
        public List<Contacts> Contacts { get; set; }
        public List<Messages> Messages { get; set; }
    }

    public class Metadata
    {
        public string DisplayPhoneNumber { get; set; }
        public string PhoneNumberId { get; set; }
    }

    public class Contacts
    {
        public Profile Profile { get; set; }
        public string WaId { get; set; }
    }

    public class Profile
    {
        public string Name { get; set; }
    }

    public class Messages
    {
        public string From { get; set; }
        public string Id { get; set; }
        public string Timestamp { get; set; }
        public Text Text { get; set; }
        public string Type { get; set; }
        public Image Image { get; set; }
        public Document document { get; set; }
        public Audio audio { get; set; }
        public Video video { get; set; }

    }

    public class Text
    {
        public string Body { get; set; }
    }

    public class Image
    {
        public string Caption { get; set; }
        public string MimeType { get; set; }
        public string Sha256 { get; set; }
        public string Id { get; set; }
    }
    public class Document
    {
        public string Id { get; set; }
        public string Caption { get; set; }
    }
    public class Audio
    {
        public string Id { get; set; }
    }
    public class Video
    {
        public string Id { get; set; }
        public string Caption { get; set; }
    }
    public class FileDetails 
    {
        public string Id { get; set; }
        public string Caption { get; set; }
    }


}
