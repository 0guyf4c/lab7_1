bool A = false;
bool B = false;
bool C = true;
bool resultA = (!A || !B) && !C;
Console.WriteLine($"a) {resultA}");
bool resultB = (!A || !B) && (A || B);
Console.WriteLine($"b) {resultB}");
bool resultC = A && B || A && C || !C;
Console.WriteLine($"c) {resultC}");
