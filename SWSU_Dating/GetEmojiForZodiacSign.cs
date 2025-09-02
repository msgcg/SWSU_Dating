using System;
using System.Collections.Generic;
using System.Text;

namespace DATING_Dating
{
    public class ZodiacConverter
    {
        private Dictionary<string, string> zodiacEmojiMap;

        public ZodiacConverter()
        {
            // ������������� ������� ������������� �������� ������ ������� � ��������������� ������
            zodiacEmojiMap = new Dictionary<string, string>
        {
            { "aries", "?" },
            { "taurus", "?" },
            { "gemini", "?" },
            { "cancer", "?" },
            { "leo", "?" },
            { "virgo", "?" },
            { "libra", "?" },
            { "scorpio", "?" },
            { "sagittarius", "?" },
            { "capricorn", "?" },
            { "aquarius", "?" },
            { "pisces", "?" },
            { "����", "?" },
            { "�����", "?" },
            { "��������", "?" },
            { "���", "?" },
            { "���", "?" },
            { "����", "?" },
            { "����", "?" },
            { "��������", "?" },
            { "�������", "?" },
            { "�������", "?" },
            { "�������", "?" },
            { "����", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
            { "?", "?" },
        };
        }

        public string GetEmojiForZodiacSign(string zodiacSign)
        {
            if (zodiacSign != null)
            {
                zodiacSign = zodiacSign.ToLower(); // �������� �������� ����� ������� � ������� �������� ��� ����������
                if (zodiacEmojiMap.ContainsKey(zodiacSign))
                {
                    return zodiacEmojiMap[zodiacSign];
                }
            }

            return "?"; // ������ ��� ������������ ����� �������
        }
    }
}


