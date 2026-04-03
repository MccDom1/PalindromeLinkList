using System;

namespace PalindromeLinkList
{
    // Linked list node
    public class ListNode
    {
        public int val;
        public ListNode next;

        public ListNode(int value)
        {
            val = value;
            next = null;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------
            // Question 1: Ransom Note
            // -------------------------------
            Console.Write("Enter ransomNote: ");
            string ransomNote = Console.ReadLine() ?? "";

            Console.Write("Enter magazine: ");
            string magazine = Console.ReadLine() ?? "";

            bool canConstruct = CanConstruct(ransomNote, magazine);
            Console.WriteLine("Can construct ransom note? " + canConstruct);

            Console.WriteLine();

            // -------------------------------
            // Question 2: Palindrome Linked List
            // Example list: 1 -> 2 -> 2 -> 1
            // -------------------------------
            ListNode head = new ListNode(1);
            head.next = new ListNode(2);
            head.next.next = new ListNode(2);
            head.next.next.next = new ListNode(1);

            bool isPalindrome = IsPalindrome(head);
            Console.WriteLine("Is linked list palindrome? " + isPalindrome);
        }

        // ----------------------------------------
        // Q1: Ransom Note
        static bool CanConstruct(string ransomNote, string magazine)
        {
            int[] count = new int[26];

            foreach (char c in magazine)
            {
                count[c - 'a']++;
            }

            foreach (char c in ransomNote)
            {
                count[c - 'a']--;

                if (count[c - 'a'] < 0)
                    return false;
            }

            return true;
        }

        // ----------------------------------------
        // Q2: Palindrome Linked List
        static bool IsPalindrome(ListNode head)
        {
            if (head == null || head.next == null)
                return true;

            // Find middle
            ListNode slow = head;
            ListNode fast = head;

            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }

            // Reverse second half
            ListNode secondHalf = ReverseList(slow);
            ListNode firstHalf = head;

            // Compare both halves
            while (secondHalf != null)
            {
                if (firstHalf.val != secondHalf.val)
                    return false;

                firstHalf = firstHalf.next;
                secondHalf = secondHalf.next;
            }

            return true;
        }

        static ListNode ReverseList(ListNode head)
        {
            ListNode prev = null;
            ListNode current = head;

            while (current != null)
            {
                ListNode next = current.next;
                current.next = prev;
                prev = current;
                current = next;
            }

            return prev;
        }
    }
}