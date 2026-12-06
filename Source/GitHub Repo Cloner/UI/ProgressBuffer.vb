Option Strict On
Option Explicit On
Option Infer Off

Imports System.Collections.Concurrent
Imports GitHub_Repo_Cloner.Core

Namespace UI

    ''' <summary>
    ''' Passes worker notifications to the next UI refresh without posting per Git progress line.
    ''' </summary>
    Friend NotInheritable Class ProgressBuffer
        Implements IProgress(Of BatchUpdate)

        ''' <summary>
        ''' The thread-safe queue of updates awaiting consumption by the UI.
        ''' </summary>
        Private ReadOnly pending As New ConcurrentQueue(Of BatchUpdate)()

        ''' <summary>
        ''' Gets whether at least one update is currently queued.
        ''' </summary>
        ''' <value>
        ''' Whether the queue currently contains at least one update.
        ''' </value>
        Public ReadOnly Property HasPending As Boolean
            Get
                Return Not Me.pending.IsEmpty
            End Get
        End Property

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ProgressBuffer"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>
        ''' Enqueues a progress update for later consumption by the UI.
        ''' </summary>
        ''' <param name="value">
        ''' The batch progress snapshot to enqueue.
        ''' </param>
        Public Sub Report(value As BatchUpdate) Implements IProgress(Of BatchUpdate).Report
            Me.pending.Enqueue(value)
        End Sub

        ''' <summary>
        ''' Attempts to remove the oldest queued update without blocking.
        ''' </summary>
        ''' <param name="value">
        ''' Receives the dequeued snapshot on success, or Nothing if the queue is empty.
        ''' </param>
        ''' <returns>
        ''' <see langword="True"/> if an update was dequeued; otherwise, <see langword="False"/>.
        ''' </returns>
        Public Function TryDequeue(ByRef value As BatchUpdate) As Boolean
            Return Me.pending.TryDequeue(value)
        End Function

    End Class
End Namespace
