// See https://aka.ms/new-console-template for more information
// FPS değişse de delta time ile hareket aynı uzaklığa yaklaşır.
const float speed = 80.0f; // piksel / saniye
foreach (int fps in new[] { 30, 60, 120 })
{
    float position = 0;
    float delta = 1.0f / fps;
    for (int frame = 0; frame < fps; frame++)
    {
        position += speed * delta;
    }
    Console.WriteLine($"{fps} FPS, 1 saniye sonra konum: {position:F2} piksel");
}
