
public class Solution
{
    public double FindMedianSortedArrays(int[] nums1, int[] nums2)
    {
        // Always binary search the shorter array.
        if (nums1.Length > nums2.Length)
        {
            return FindMedianSortedArrays(nums2, nums1);
        }

        int firstLength = nums1.Length;
        int secondLength = nums2.Length;

        int searchLow = 0;
        int searchHigh = firstLength;

        while (searchLow <= searchHigh)
        {
            int firstCut = searchLow + (searchHigh - searchLow) / 2;

            int secondCut = (firstLength + secondLength + 1) / 2 - firstCut;

            int firstLeftMax = firstCut == 0
                ? int.MinValue
                : nums1[firstCut - 1];

            int firstRightMin = firstCut == firstLength
                ? int.MaxValue
                : nums1[firstCut];

            int secondLeftMax = secondCut == 0
                ? int.MinValue
                : nums2[secondCut - 1];

            int secondRightMin = secondCut == secondLength
                ? int.MaxValue
                : nums2[secondCut];

            if (firstLeftMax <= secondRightMin &&
                secondLeftMax <= firstRightMin)
            {
                if ((firstLength + secondLength) % 2 == 0)
                {
                    return ((double)Math.Max(
                                firstLeftMax, secondLeftMax)
                            + Math.Min(
                                firstRightMin, secondRightMin)) / 2;
                }

                return Math.Max(firstLeftMax, secondLeftMax);
            }
            else if (firstLeftMax > secondRightMin)
            {
                searchHigh = firstCut - 1;
            }
            else
            {
                searchLow = firstCut + 1;
            }
        }

        throw new ArgumentException("Input arrays must be sorted.");
    }
}
