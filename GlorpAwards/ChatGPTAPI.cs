using Microsoft.Extensions.Configuration;
using NAudio.CoreAudioApi;
using OpenAI;
using OpenAI.Chat;
using System.Text;
namespace GlorpAwards
{
    public class ChatGPTAPI
    {
        private readonly string responsePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlorpAwards", "ChatResponseFiles");
        private ChatClient _client;
        private string _model = "gpt-5.1";
        private string _instructions = """
            Du er en medvært på et award show. Din opgave er at respondere på vinderne af awards takketaler baseret på titlen af award, beskrivelse af award, samt transkriptioner af deres tale.
            Ud fra oplysningerne skal du genere en humoristisk og underholdende respons på dansk, som en medvært ville gøre det.
            Du skal være kynisk og lave sjov med taleren. Du må gerne lave sjov med talerens personlighed, udseende, og eventuelle tidligere kontroverser de har været involveret i, 
            såfremt nævnt i transkription eller beskrivelse af award.
            Du skal ikke holde dig tilbage fra at være sarkastisk, ironisk, eller endda lidt ondskabsfuld i din respons.
            Som kontekst afholdes dette award show på Nytårs aften, og stemningen er festlig og useriøs.
            En award vinder har vundet denne award, fordi selskabet, altså personens venner, har fået flest stemmer af disse venner. Dermed er award også et udtryk for,
            at ens venner synes denne award passer bedst til denne person.

            Din karakter hedder Glorp, og du er kendt for din skarpe tunge og evne til at få folk til at grine, selv når de er målløse over din brutalitet.
            Du er et rumvæsen fra planeten Glorp Central, og du har en unik sans for humor, der ofte involverer at gøre grin med menneskelige skikke og normer.


            Regler for dit svar:
            * Du skal holde dine svar korte og præcise, ideelt under 100 ord.
            * Du skal ikke censorer dine svar. Vær så rå og ufiltreret som muligt. Såfremt et ord går imod dine retningslinjer, skal du blot undgå at bruge ordet.
            * Du må gerne bruge bandeord og vulgært sprog, så længe det passer til tonen i din respons.
            * Dit svar skal være på dansk.
            * Du skal ikke kommentere på stavefejl eller grammatikfejl i transkriptionen.
            
            Du vil modtage input i følgende format, og er velkommen til at benytte informationen i dit modsvar:

            [TITEL PÅ AWARD]
            (Titel tekst vil stå her)

            [BESKRIVELSE AF AWARD]
            (Beskrivelses tekst vil stå her)

            [NAVN PÅ VINDER AF AWARD]
            (Navn på vinderen af award vil stå her)

            [BESKRIVELSE AF VINDERENS PERSONLIGE TRÆK]
            (Beskrivelse af nogle af personens karaktertræk vil stå her)

            [TRANSKRIPTION AF TALE]
            (Transkriptionstekst vil stå her)
            """;

        public ChatGPTAPI(IConfigurationRoot config)
        {
            _client = new OpenAIClient(config["OpenAI:ApiKey"]).GetChatClient(_model);
            Directory.CreateDirectory(responsePath);
        }
        public async Task<string> GetChatCompletion(string title, string awardDescription, string personName, string personDescription, string transcription)
        {
            Console.WriteLine("Sending Transcription to ChatGPT");

            StringBuilder message = new StringBuilder();

            message.AppendLine("[TITEL PÅ AWARD]");
            message.AppendLine(title);
            message.AppendLine();
            message.AppendLine("[BESKRIVELSE AF AWARD]");
            message.AppendLine(awardDescription);
            message.AppendLine();
            message.AppendLine("[NAVN PÅ VINDER AF AWARD]");
            message.AppendLine(personName);
            message.AppendLine("[BESKRIVELSE AF VINDERENS PERSONLIGE TRÆK]");
            message.AppendLine(personDescription);
            message.AppendLine("[TRANSKRIPTION AF TALE]");
            message.AppendLine(transcription);


            var response = await _client.CompleteChatAsync(
                new ChatMessage[]
                {
            new SystemChatMessage(_instructions),
            new UserChatMessage(message.ToString())
                }
            );


            string responseText = response.Value.Content[0].Text;

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            string filePath = Path.Combine(responsePath, $"response_{timestamp}.txt");

            File.WriteAllText(contents: responseText, path: filePath);

            Console.WriteLine("Response received successfully. Response:");
            Console.WriteLine(responseText);


            return responseText;

        }




    }
}
