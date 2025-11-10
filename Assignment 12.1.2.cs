/* Assignment 12.1.2
Given the head of a singly linked list, return true if it is a palindrome or false otherwise.

example 1:
Input: head = [1,2,2,1]
Output: true

example 2:
Input: head = [1,2]
Output: false
*/
namespace Assignment_12._1._2
{
    public class Solution
    {
        public bool IsPalindrome(ListNode head)
        {
            // edge cases, empty list or single node
            if (head == null || head.next == null)
                return true;

            // Find middle using slow/fast pointer
            ListNode slow = head;
            ListNode fast = head;
            ListNode prev = null;

            // Reverse first half while finding middle
            while (fast != null && fast.next != null)
            {
                fast = fast.next.next;

                // Reverse first half
                ListNode nextNode = slow.next;
                slow.next = prev;
                prev = slow;
                slow = nextNode;
            }

            // If odd length, skip middle element
            ListNode secondHalf = fast == null ? slow : slow.next;

            // Compare reversed first half with second half
            while (prev != null && secondHalf != null)
            {
                if (prev.val != secondHalf.val)
                    return false;

                prev = prev.next;
                secondHalf = secondHalf.next;
            }

            return true;
        }
    }
}