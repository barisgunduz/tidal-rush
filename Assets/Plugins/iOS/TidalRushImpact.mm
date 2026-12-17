#import <UIKit/UIKit.h>

extern "C" void TidalRushImpact(int strong)
{
    UIImpactFeedbackStyle style = strong ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleLight;
    UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:style];
    [generator impactOccurred];
#if !__has_feature(objc_arc)
    [generator release];
#endif
}
