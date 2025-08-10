# LogViewer

# 使用方法

1. 
``` C#
using NLog;
using LogViewer;
```

2. 
``` C#
private static readonly Logger logger = LogManager.GetCurrentClassLogger();
LogViewerForm logWinForm = new LogViewerForm();

```

3. 
``` C#
logWinForm.Show();
```

4. 

``` c#
logger.Info("message");
```



