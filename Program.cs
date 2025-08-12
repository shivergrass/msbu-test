
class Entry {

    public static void Main() {
        int a = Solution(
            [5, 3],
            new List<int>() {3,7,3,7,7},
            new List<int>() {2,4,2,2,3}
        );
        Console.WriteLine($"{a}");
    }
    public static int Solution(
        int[] inp0, // [len of inp1 and inp2, kemahiran juned]
        List<int> inp1, // kemahiran lawan 
        List<int> inp2 // skor yg didapat setelah mengalahkan lawan
    ) {
        int inp_len = inp0[0];
        int rank = inp0[1];
        List<int> exclusion_idx = new();

        bool has_competition = true;
        bool tick = false;
        while (has_competition) {

            tick = false;
            for (int i = 0; i < inp_len; i++) { // inner loop
                if (inp1[i] > rank || exclusion_idx.Contains(i)) {
                    continue;
                }

                exclusion_idx.Add(i);
                rank += inp2[i];
                tick |= true;
                break;
            }

            has_competition &= tick;
        }

        return rank;
    }
}