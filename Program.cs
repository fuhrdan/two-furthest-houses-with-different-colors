//*****************************************************************************
//** 2078. Two Furthest Houses With Different Colors                leetcode **
//*****************************************************************************

int maxDistance(int* colors, int colorsSize) {
    int n = colorsSize;
    if (colors[0] != colors[n - 1]) {
        return n - 1;
    }
    int i = 1, j = n - 2;
    while (colors[i] == colors[0]) {
        i++;
    }
    while (colors[j] == colors[0]) {
        j--;
    }
    if(n - i - 1 > j) return n - i - 1;
    else return j;
}
