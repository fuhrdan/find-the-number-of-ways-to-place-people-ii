//*****************************************************************************
//** 3025. Find the Number of Ways to Place People II               leetcode **
//*****************************************************************************
//** Alice builds fences with care in her hand,                              **
//** Bob takes his place where the rules understand.                         **
//** Others must stay far outside of their square,                           **
//** Only then joy replaces her stare.                                       **
//*****************************************************************************
//** When you write code that works the first time, it can be reused         **
//** but I repeat myself                                                     **
//*****************************************************************************

int cmp(const void* a, const void* b)
{
    int* p1 = *(int**)a;
    int* p2 = *(int**)b;
    if (p1[0] != p2[0])
        return p1[0] - p2[0];
    return p2[1] - p1[1];
}

int numberOfPairs(int** points, int pointsSize, int* pointsColSize)
{
    int ans = 0;
    qsort(points, pointsSize, sizeof(int*), cmp);

    for (int i = 0; i < pointsSize; i++)
    {
        int maxY = INT_MIN;
        for (int j = i + 1; j < pointsSize; j++)
        {
            if (points[i][1] >= points[j][1] && points[j][1] > maxY)
            {
                ans++;
                maxY = points[j][1];
            }
        }
    }

    return ans;
}