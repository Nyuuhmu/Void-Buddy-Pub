using System.Collections.Concurrent;

namespace Void_Buddy.Internals {

    public class AutoQueue<T> {

        public ConcurrentQueue<T> Queue { get; } = new();

        public int Interval { get; private set; }
        public int Cooldown { get; private set; }
        public int TimeRemaining { get; private set; }

        public Action<T> Action { get; private set; }

        private readonly CancellationTokenSource CTS = new();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public AutoQueue(int _interval, int _cooldown, Action<T> _action) {
            Interval = _interval;
            Cooldown = _cooldown;
            TimeRemaining = _interval;
            Action = _action;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Enqueue(T _item) {
            Queue.Enqueue(_item);
        }

        public void Delay(int _delay) {
            TimeRemaining += _delay;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public Task StartAsync() {
            return Task.Run(async () => {
                const int tick = 100;

                while (!CTS.Token.IsCancellationRequested) {
                    await Task.Delay(tick, CTS.Token);

                    TimeRemaining -= tick;

                    if (TimeRemaining <= 0) {
                        if (Queue.TryDequeue(out var item)) {
                            System.Windows.Application.Current.Dispatcher.Invoke(() => {
                                Action?.Invoke(item);
                            });

                            TimeRemaining = Cooldown;
                        } else { TimeRemaining = Interval; }
                    }
                }
            });
        }

        public void Stop() => CTS.Cancel();
    }
}
