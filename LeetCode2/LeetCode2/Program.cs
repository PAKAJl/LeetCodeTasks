Solution.AddTwoNumbers(new ListNode(2, new ListNode(0, new ListNode(3))),
    new ListNode(5, new ListNode(0, new ListNode(4))));
// Definition for singly-linked list.
 public class ListNode {
      public int val;
      public ListNode next;
      public ListNode(int val=0, ListNode next=null) {
         this.val = val;
         this.next = next;
      }
 }
public static class Solution {
    public static ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        ListNode res = new ListNode();
        ListNode cur = res;
        
        int i = 0;
        bool greaterTen = false;
        do
        {
            cur.val = l1.val + l2.val;
            if (greaterTen)
            {
                cur.val++;
                greaterTen = false;
            }
            if (cur.val > 9)
            {
                
                greaterTen = true;
                cur.val = cur.val % 10;
                Console.WriteLine(cur.val);
            }
            
            
            
            if (l1.next == null)
                l1.next = new ListNode(); 
            if (l2.next == null)
                l2.next = new ListNode();
            
            if (l1.next.val == 0 && l2.next.val == 0 && !greaterTen && l1.next.next == null && l2.next.next == null)
            {
                break;
            }
            else
            {
                cur.next = new ListNode();
                cur = cur.next; 
            }
            
            l2 = l2.next;
            l1 = l1.next;
            
            i++;
            
        } while (i < 100);
        Console.WriteLine(ConvertToString(res));
        return res;
    }
    
    public static string ConvertToString(ListNode InputNode)
    {
        string str = "";
        ListNode node = InputNode;
        str += node.val.ToString();
        for (int i = 0; i < 100; i++)
        {
            if (node.next != null)
            {
                node = node.next;
                str += node.val.ToString();
            }
        }
        
        return str;
    }
}

