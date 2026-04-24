using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;

namespace myProjectStart.Models
{
    partial class dbContext
    {

        public int SaveWithoutSession()
        {
            return base.SaveChanges();
        }

        public override int SaveChanges()
        {
            ObjectContext context = ((IObjectContextAdapter)this).ObjectContext;

            //Find all Entities that are Added/Modified that inherit from my EntityBase
            IEnumerable<ObjectStateEntry> objectStateEntries =
                from e in context.ObjectStateManager.GetObjectStateEntries(EntityState.Added | EntityState.Modified | EntityState.Unchanged)
                where
                    e.IsRelationship == false &&
                    e.Entity != null &&
                    typeof(IDataUpdated).IsAssignableFrom(e.Entity.GetType())
                select e;


            var currentTime = DateTime.Now;

            foreach (var entry in objectStateEntries)
            {
                var entityBase = entry.Entity as IDataUpdated;

                var userName = AppsCore.mySession.Current == null ? AppsCore.Code_util.GetUserGeneric() : AppsCore.mySession.Current.Username;

                if (entry.State == EntityState.Added)
                {
                    entityBase.InsertedBy = userName;
                    entityBase.Inserted = currentTime;
                }

                CheckIfModified(entry, context);

                if (entry.State != EntityState.Unchanged)
                {
                    entityBase.ModifiedBy = userName;
                    entityBase.Modified = currentTime;
                }
            }

            return base.SaveChanges();
        }

        public static void CheckIfModified(ObjectStateEntry entry, ObjectContext context)
        {
            if (entry.State == EntityState.Modified || entry.State == EntityState.Unchanged)
            {
                var orig = entry.OriginalValues;
                CurrentValueRecord curr = entry.CurrentValues;

                bool changed = false;
                for (int i = 0; i < orig.FieldCount && !changed; ++i)
                {
                    object origValue = orig.GetValue(i);
                    object curValue = curr.GetValue(i);
                    if (!origValue.Equals(curValue) && (!(origValue is byte[]) || !((byte[])origValue).SequenceEqual((byte[])curValue)))
                    {
                        changed = true;
                    }
                }

                if (changed)
                {
                    entry.ChangeState(EntityState.Modified);
                }
                else
                {
                    entry.ChangeState(EntityState.Unchanged);
                }
            }
        }
    }
}