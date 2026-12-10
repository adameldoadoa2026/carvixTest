// ============================================================
// TEMPORARY FILE. Member 1 owns the real models and data structures.
// When Member 1 sends his version: DELETE this file and replace
// the names below (Booking, Review, Activity, LinkedList, AppState)
// with his real ones.
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;

namespace CarService   // change to your project's namespace
{
    public enum BookingStatus { Waiting, InProgress, Completed, Cancelled }

    public class Booking
    {
        public int Id;
        public string CustomerName;
        public double TotalPrice;
        public BookingStatus Status = BookingStatus.Waiting;
        public bool IsPaid;
        public bool PointsAwarded;
        public int Progress;          // 0..100
    }

    public class Review
    {
        public int BookingId;
        public int Stars;             // 1..5
        public string Comment;
    }

    public class Activity
    {
        public string Description;
        public DateTime Date = DateTime.Now;
    }

    public class SimpleNode<T>
    {
        public T Data;
        public SimpleNode<T> Next;
    }

    // Simple singly linked list (stand-in for Member 1's LinkedList)
    public class SimpleLinkedList<T> : IEnumerable<T>
    {
        private SimpleNode<T> head;

        public void AddFirst(T item)
        {
            head = new SimpleNode<T> { Data = item, Next = head };
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (var n = head; n != null; n = n.Next) yield return n.Data;
        }

        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
    }

    public static class AppState
    {
        public static List<Booking> Bookings = new List<Booking>();
        public static List<Review> Reviews = new List<Review>();
        public static SimpleLinkedList<Activity> Activities = new SimpleLinkedList<Activity>();
        public static int Points = 0;
    }
}
