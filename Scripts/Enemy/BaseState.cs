

public abstract class BaseState         //抽象类(abstract:抽象)
{
    protected Enemy currentEnemy;           //protected访问所有继承的子类
    public abstract void OnEnter(Enemy enemy);
    public abstract void LogicUpdate();     //逻辑更新
    public abstract void PhysicsUpdate();   //物理更新
    public abstract void OnExit();
}
