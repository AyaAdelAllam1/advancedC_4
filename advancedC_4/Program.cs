using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace advancedC_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            static Hashtable FrequencyUsingHashtable(int[] arr)
            {
                Hashtable ht = new Hashtable();
                for (int i = 0; i < arr.Length; i++)
                {
                    int x = arr[i];
                    if (ht.ContainsKey(x)) ht[x] = (int)ht[x] + 1;
                    else ht[x] = 1;
                }
                return ht;
            }
            #endregion

            #region q2
            static object KeyWithHighestValue(Hashtable ht)
            {
                if (ht.Count == 0) return null;
                object maxKey = null;
                int maxVal = int.MinValue;

                var keys = new ArrayList(ht.Keys);
                for (int i = 0; i < keys.Count; i++)
                {
                    object key = keys[i];
                    if (ht[key] is int val && val > maxVal)
                    {
                        maxVal = val;
                        maxKey = key;
                    }
                }
                return maxKey;
            }
            #endregion

            #region q3
            static List<object> KeysForTargetValue(Hashtable ht, object targetValue)
            {
                var keys = new List<object>();
                var allKeys = new ArrayList(ht.Keys);

                for (int i = 0; i < allKeys.Count; i++)
                {
                    object key = allKeys[i];
                    object value = ht[key];
                    if ((value == null && targetValue == null) || (value != null && value.Equals(targetValue)))
                        keys.Add(key);
                }
                return keys;
            }
            #endregion

            #region q4
            static List<List<string>> GroupAnagrams(string[] strs)
            {
                var map = new Dictionary<string, List<string>>();
                for (int i = 0; i < strs.Length; i++)
                {
                    char[] arr = strs[i].ToCharArray();
                    Array.Sort(arr);
                    string key = new string(arr);
                    if (!map.ContainsKey(key)) map[key] = new List<string>();
                    map[key].Add(strs[i]);
                }
                return map.Values.ToList();
            }
            #endregion

            #region q5
            static bool ContainsDuplicates(int[] nums)
            {
                var set = new HashSet<int>();
                for (int i = 0; i < nums.Length; i++)
                {
                    if (!set.Add(nums[i])) return true;
                }
                return false;
            }
            #endregion

            #region q6
            static SortedDictionary<int, string> ManageStudents()
            {
                var sd = new SortedDictionary<int, string>();
                sd.Add(102, "Alice");
                sd[101] = "Bob";
                sd.Remove(102);

                return sd; 
            }
            #endregion

            #region q7
            static SortedList<int, string> ManageEmployees()
            {
                var emp = new SortedList<int, string>();
                emp.Add(2002, "Ahmed");
                emp.Add(1001, "Mona");
                emp[1500] = "Omar";
                emp.Remove(2002);
                return emp;
            }
            #endregion

            #region q8
            static List<int> FindMissingNumbers(int[] arr, int N)
            {
                var present = new bool[N + 1];
                for (int i = 0; i < arr.Length; i++)
                    if (arr[i] >= 1 && arr[i] <= N) present[arr[i]] = true;
                var missing = new List<int>();
                for (int i = 1; i <= N; i++)
                    if (!present[i]) missing.Add(i);
                return missing;
            }
            #endregion

            #region q9
            static HashSet<int> UniqueValuesFromList(List<int> list)
            {
                var set = new HashSet<int>();
                for (int i = 0; i < list.Count; i++)
                    set.Add(list[i]);
                return set;
            }
            #endregion

            #region q10
            static Hashtable SwapHashtable(Hashtable ht)
            {
                var newHt = new Hashtable();
                var keys = new ArrayList(ht.Keys);
                for (int i = 0; i < keys.Count; i++)
                {
                    object key = keys[i];
                    newHt[ht[key]] = key;
                }
                return newHt;
            }
            #endregion

            #region q11
            static HashSet<T> UnionOfSets<T>(HashSet<T> a, HashSet<T> b)
            {
                var res = new HashSet<T>(a);
                res.UnionWith(b);
                return res;
            }
            #endregion

            #region q12
            static int CountKeysStartingWith(Dictionary<string, int> dict, char targetChar)
            {
                var keys = dict.Keys.ToList();
                int count = 0;
                for (int i = 0; i < keys.Count; i++)
                    if (!string.IsNullOrEmpty(keys[i]) && keys[i][0] == targetChar) count++;
                return count;
            }
            #endregion

            #region q13
            static List<int> ElementsGreaterThan(SortedSet<int> sortedSet, int target)
            {
                var list = new List<int>();
                var arr = sortedSet.ToArray();
                for (int i = 0; i < arr.Length; i++)
                    if (arr[i] > target) list.Add(arr[i]);
                return list;
            }
            #endregion

            #region q14
            static List<int> KeysWithEvenValues(SortedList<int, int> sortedList)
            {
                var keys = sortedList.Keys.ToList();
                var result = new List<int>();
                for (int i = 0; i < keys.Count; i++)
                    if (sortedList[keys[i]] % 2 == 0) result.Add(keys[i]);
                return result;
            }
            #endregion


        }
    }
}