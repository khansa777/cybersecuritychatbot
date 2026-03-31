using System;
using System.Collections.Generic;
using System.Text;

namespace cybersecuritychatbot
public class Chatbot

using System;
using System.Media;
using System.Threading;

namespace CyberSecurityChatbot
{
    public class Chatbot
    {
        private string userName;

        public void StartChat()
        {
            PlayVoiceGreeting();
            DisplayAsciiArt();
            GetUserName();
            ChatLoop();
        }

        // 🎤 Voice Greeting
        private void PlayVoiceGreeting()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("greeting.wav.wav");
                player.Play();
            }
            catch (Exception)
            {
                Console.WriteLine("⚠️ Voice greeting could not be played.");
            }
        }

        // 🎨 ASCII ART
        private void DisplayAsciiArt()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("   🔐 CYBER SECURITY AWARENESS BOT 🔐");
            Console.WriteLine("========================================");
            Console.WriteLine(@"
      _______
     /       \
    |  🔒 🔒  |
    |   ^_^   |
     \_______/
");
            Console.ResetColor();
        }

        // 👤 Get User Name
        private void GetUserName()
        {
            Console.Write("\nEnter your name: ");
            userName = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(userName))
            {
                Console.Write("⚠️ Please enter a valid name: ");
                userName = Console.ReadLine();
            }

            Console.WriteLine($"\nHello {userName}! 👋 Welcome to Cybersecurity Bot.");
        }

        // 🔁 Chat Loop
        private void ChatLoop()
        {
            string input;

            do
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nYou: ");
                Console.ResetColor();

                input = Console.ReadLine().ToLower();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Bot: ⚠️ I didn’t catch that. Try typing something.");
                    continue;
                }

                Respond(input);

            } while (input != "exit");

            Console.WriteLine("\nBot: Stay safe online! Goodbye 👋");
        }

        // 🤖 Response System
        private void Respond(string input)
        {
            if (input.Contains("how are you"))
            {
                TypeEffect("Bot: I'm just code, but I'm running perfectly 😎");
            }
            else if (input.Contains("purpose"))
            {
                TypeEffect("Bot: My purpose is to help you stay safe online 🔐");
            }
            else if (input.Contains("password"))
            {
                TypeEffect("Bot: Use strong, unique passwords and never share them!");
            }
            else if (input.Contains("phishing"))
            {
                TypeEffect("Bot: Be careful of suspicious emails asking for personal info.");
            }
            else if (input.Contains("safe browsing"))
            {
                TypeEffect("Bot: Always check URLs and avoid clicking unknown links.");
            }
            else if (input.Contains("what can i ask"))
            {
                TypeEffect("Bot: You can ask about passwords, phishing, or safe browsing!");
            }
            else if (input == "exit")
            {
                // handled in loop
            }
            else
            {
                TypeEffect("Bot: 🤔 I didn’t quite understand that. Could you rephrase?");
            }
        }

        // ⌨️ Typing Effect
        private void TypeEffect(string message)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(20);
            }
            Console.WriteLine();
        }
    }
}
